using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace C2Eat.Services
{
    /// <summary>
    /// Downloads map tiles from a tile server and caches them in memory and on disk,
    /// following the OpenStreetMap tile usage policy: an identifying User-Agent,
    /// few parallel downloads and no repeated downloads of the same tile.
    /// </summary>
    public sealed class CachedMapTileSource : IMapTileSource
    {
        private const int MaxParallelDownloads = 2;
        private const int MaxTexturesInMemory = 256;
        private const int TimeoutSeconds = 15;
        private static readonly TimeSpan DiskCacheLifetime = TimeSpan.FromDays(7);

        private readonly string urlTemplate;
        private readonly string userAgent;
        private readonly string diskCacheFolder;

        // Least recently used tiles are at the front of the list and are evicted first.
        private readonly Dictionary<string, LinkedListNode<CachedTile>> memoryCache = new Dictionary<string, LinkedListNode<CachedTile>>();
        private readonly LinkedList<CachedTile> usageOrder = new LinkedList<CachedTile>();

        private readonly Dictionary<string, List<Action<Texture2D>>> waitingCallbacks = new Dictionary<string, List<Action<Texture2D>>>();
        // Last in, first out: the tiles requested most recently are the ones on screen now.
        private readonly List<TileId> downloadQueue = new List<TileId>();
        private int activeDownloads;
        private bool failureLogged;

        /// <param name="urlTemplate">Tile URL with {z}, {x} and {y} placeholders.</param>
        /// <param name="userAgent">Identifies the app to the tile server, as its usage policy requires.</param>
        /// <param name="diskCacheFolder">Folder for cached tile files.</param>
        public CachedMapTileSource(string urlTemplate, string userAgent, string diskCacheFolder)
        {
            if (string.IsNullOrWhiteSpace(urlTemplate) || !urlTemplate.Contains("{z}") || !urlTemplate.Contains("{x}") || !urlTemplate.Contains("{y}"))
                throw new ArgumentException("Tile URL template must contain {z}, {x} and {y}.", nameof(urlTemplate));
            if (string.IsNullOrWhiteSpace(userAgent))
                throw new ArgumentException("A User-Agent is required by the tile usage policy.", nameof(userAgent));

            this.urlTemplate = urlTemplate;
            this.userAgent = userAgent;
            this.diskCacheFolder = diskCacheFolder ?? throw new ArgumentNullException(nameof(diskCacheFolder));
        }

        public void RequestTile(int zoom, int x, int y, Action<Texture2D> onLoaded)
        {
            if (onLoaded == null)
                throw new ArgumentNullException(nameof(onLoaded));

            var tile = new TileId(zoom, x, y);

            if (memoryCache.TryGetValue(tile.Key, out LinkedListNode<CachedTile> node))
            {
                usageOrder.Remove(node);
                usageOrder.AddLast(node);
                onLoaded(node.Value.Texture);
                return;
            }

            if (waitingCallbacks.TryGetValue(tile.Key, out List<Action<Texture2D>> callbacks))
            {
                callbacks.Add(onLoaded);
                MoveToFrontOfQueue(tile);
                return;
            }

            if (TryLoadFromDisk(tile, out Texture2D cached))
            {
                AddToMemory(tile, cached);
                onLoaded(cached);
                return;
            }

            waitingCallbacks.Add(tile.Key, new List<Action<Texture2D>> { onLoaded });
            downloadQueue.Add(tile);
            StartDownloads();
        }

        private void MoveToFrontOfQueue(TileId tile)
        {
            int index = downloadQueue.FindIndex(queued => queued.Key == tile.Key);
            if (index < 0)
                return; // already downloading
            downloadQueue.RemoveAt(index);
            downloadQueue.Add(tile);
        }

        private void StartDownloads()
        {
            while (activeDownloads < MaxParallelDownloads && downloadQueue.Count > 0)
            {
                TileId tile = downloadQueue[downloadQueue.Count - 1];
                downloadQueue.RemoveAt(downloadQueue.Count - 1);
                Download(tile);
            }
        }

        private void Download(TileId tile)
        {
            string url = urlTemplate
                .Replace("{z}", tile.Zoom.ToString())
                .Replace("{x}", tile.X.ToString())
                .Replace("{y}", tile.Y.ToString());

            var request = UnityWebRequest.Get(url);
            request.SetRequestHeader("User-Agent", userAgent);
            request.timeout = TimeoutSeconds;
            activeDownloads++;

            request.SendWebRequest().completed += _ =>
            {
                activeDownloads--;
                byte[] data = request.result == UnityWebRequest.Result.Success ? request.downloadHandler.data : null;
                string error = request.error;
                request.Dispose();

                Texture2D texture = data != null ? DecodeImage(data) : null;
                if (texture != null)
                {
                    SaveToDisk(tile, data);
                    AddToMemory(tile, texture);
                    NotifyWaiting(tile, texture);
                }
                else
                {
                    waitingCallbacks.Remove(tile.Key); // a later request will try again
                    LogFailureOnce($"[C2Eat] Map tile {tile.Key} could not be loaded: {error ?? "invalid image"}. Check the internet connection.");
                }

                StartDownloads();
            };
        }

        private void NotifyWaiting(TileId tile, Texture2D texture)
        {
            if (!waitingCallbacks.TryGetValue(tile.Key, out List<Action<Texture2D>> callbacks))
                return;
            waitingCallbacks.Remove(tile.Key);
            foreach (Action<Texture2D> callback in callbacks)
                callback(texture);
        }

        private void AddToMemory(TileId tile, Texture2D texture)
        {
            memoryCache[tile.Key] = usageOrder.AddLast(new CachedTile(tile.Key, texture));

            while (usageOrder.Count > MaxTexturesInMemory)
            {
                CachedTile oldest = usageOrder.First.Value;
                usageOrder.RemoveFirst();
                memoryCache.Remove(oldest.Key);
                UnityEngine.Object.Destroy(oldest.Texture);
            }
        }

        private bool TryLoadFromDisk(TileId tile, out Texture2D texture)
        {
            texture = null;
            string path = DiskPath(tile);
            try
            {
                if (!File.Exists(path) || DateTime.UtcNow - File.GetLastWriteTimeUtc(path) > DiskCacheLifetime)
                    return false;
                texture = DecodeImage(File.ReadAllBytes(path));
                return texture != null;
            }
            catch (IOException)
            {
                return false;
            }
        }

        private void SaveToDisk(TileId tile, byte[] data)
        {
            string path = DiskPath(tile);
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllBytes(path, data);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                LogFailureOnce($"[C2Eat] Map tile cache could not be written: {exception.Message}");
            }
        }

        private string DiskPath(TileId tile) =>
            Path.Combine(diskCacheFolder, tile.Zoom.ToString(), tile.X.ToString(), tile.Y + ".png");

        private static Texture2D DecodeImage(byte[] data)
        {
            var texture = new Texture2D(2, 2, TextureFormat.RGB24, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            if (texture.LoadImage(data, markNonReadable: true))
                return texture;

            UnityEngine.Object.Destroy(texture);
            return null;
        }

        private void LogFailureOnce(string message)
        {
            if (failureLogged)
                return;
            failureLogged = true;
            Debug.LogWarning(message);
        }

        private readonly struct TileId
        {
            public readonly int Zoom;
            public readonly int X;
            public readonly int Y;
            public readonly string Key;

            public TileId(int zoom, int x, int y)
            {
                Zoom = zoom;
                X = x;
                Y = y;
                Key = $"{zoom}/{x}/{y}";
            }
        }

        private readonly struct CachedTile
        {
            public readonly string Key;
            public readonly Texture2D Texture;

            public CachedTile(string key, Texture2D texture)
            {
                Key = key;
                Texture = texture;
            }
        }
    }
}
