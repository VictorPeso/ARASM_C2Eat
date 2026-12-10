using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace C2Eat.Services
{
    /// <summary>
    /// <see cref="IModelStore"/> on the local disk: one "&lt;dish-id&gt;.glb" per dish plus a small JSON index
    /// with the scale of each model. The index is re-read on every query, so changes made by another
    /// instance (e.g. an Editor tool while in Play Mode) are picked up.
    /// </summary>
    public sealed class LocalModelStore : IModelStore
    {
        /// <summary>Folder name under the app's persistent data folder.</summary>
        public const string DefaultFolderName = "Models";

        private const string IndexFileName = "models.json";
        private const float MinScale = 0.05f;
        private const float MaxScale = 20f;
        private static readonly byte[] GlbMagic = { (byte)'g', (byte)'l', (byte)'T', (byte)'F' };

        private readonly string folder;

        public event Action<string> ModelChanged;

        public LocalModelStore(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
                throw new ArgumentException("A folder is required.", nameof(folder));
            this.folder = folder;
        }

        public bool TryGetModel(string dishId, out StoredModel model)
        {
            model = default;
            Index index = ReadIndex();
            Entry entry = index.entries.Find(e => e.dishId == dishId);
            if (entry == null)
                return false;

            model = new StoredModel(Path.Combine(folder, entry.fileName), entry.scale);
            return true;
        }

        public void SaveModel(string dishId, string sourceFilePath)
        {
            string fileName = FileNameFor(dishId);
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath))
                throw new InvalidModelFileException($"File not found: {sourceFilePath}");
            if (!HasGlbHeader(sourceFilePath))
                throw new InvalidModelFileException($"Not a GLB (binary glTF) file: {Path.GetFileName(sourceFilePath)}");

            Directory.CreateDirectory(folder);
            File.Copy(sourceFilePath, Path.Combine(folder, fileName), overwrite: true);

            Index index = ReadIndex();
            index.entries.RemoveAll(e => e.dishId == dishId);
            index.entries.Add(new Entry { dishId = dishId, fileName = fileName, scale = 1f });
            WriteIndex(index);
            ModelChanged?.Invoke(dishId);
        }

        public void SetScale(string dishId, float scale)
        {
            Index index = ReadIndex();
            Entry entry = index.entries.Find(e => e.dishId == dishId);
            if (entry == null)
                throw new InvalidOperationException($"Dish '{dishId}' has no uploaded model.");

            entry.scale = Mathf.Clamp(scale, MinScale, MaxScale);
            WriteIndex(index);
            ModelChanged?.Invoke(dishId);
        }

        public void RemoveModel(string dishId)
        {
            Index index = ReadIndex();
            Entry entry = index.entries.Find(e => e.dishId == dishId);
            if (entry == null)
                return;

            index.entries.Remove(entry);
            WriteIndex(index);
            string path = Path.Combine(folder, entry.fileName);
            if (File.Exists(path))
                File.Delete(path);
            ModelChanged?.Invoke(dishId);
        }

        private static string FileNameFor(string dishId)
        {
            if (string.IsNullOrWhiteSpace(dishId) || dishId.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new ArgumentException($"Dish id '{dishId}' cannot be used as a file name.", nameof(dishId));
            return dishId + ".glb";
        }

        private static bool HasGlbHeader(string path)
        {
            var header = new byte[GlbMagic.Length];
            using (FileStream stream = File.OpenRead(path))
            {
                if (stream.Read(header, 0, header.Length) != header.Length)
                    return false;
            }

            for (int i = 0; i < header.Length; i++)
                if (header[i] != GlbMagic[i])
                    return false;
            return true;
        }

        private Index ReadIndex()
        {
            string path = Path.Combine(folder, IndexFileName);
            if (!File.Exists(path))
                return new Index();

            try
            {
                return JsonUtility.FromJson<Index>(File.ReadAllText(path)) ?? new Index();
            }
            catch (ArgumentException exception) // malformed JSON
            {
                Debug.LogWarning($"[C2Eat] Model index is damaged and will be ignored: {exception.Message}");
                return new Index();
            }
        }

        private void WriteIndex(Index index)
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, IndexFileName), JsonUtility.ToJson(index, prettyPrint: true));
        }

        [Serializable]
        private sealed class Index
        {
            public List<Entry> entries = new List<Entry>();
        }

        [Serializable]
        private sealed class Entry
        {
            public string dishId;
            public string fileName;
            public float scale = 1f;
        }
    }
}
