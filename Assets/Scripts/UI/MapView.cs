using System;
using System.Collections.Generic;
using C2Eat.Domain;
using C2Eat.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace C2Eat.UI
{
    /// <summary>
    /// Slippy map drawn with uGUI: shows the tiles around a center point and places markers on it.
    /// Drag to pan, mouse wheel or pinch to zoom. Panning is limited to a geographic area.
    /// Positions are kept in Web Mercator normalized coordinates (0..1, y grows to the south).
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class MapView : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler, IPointerClickHandler
    {
        [SerializeField] private RectTransform tileLayer;
        [SerializeField] private RectTransform markerLayer;
        [SerializeField] private MapMarker markerPrefab;
        [Tooltip("The user's position dot, drawn between the tiles and the restaurant markers.")]
        [SerializeField] private RectTransform userLocationMarker;

        [Header("Appearance")]
        [Tooltip("On-screen size of one map tile, in canvas units (tile images are 256 px).")]
        [SerializeField] private float tileSize = 384f;
        [SerializeField] private Color highlightedMarkerColor = new Color32(0xF2, 0xA5, 0x41, 0xFF);
        [SerializeField] private Color markerColor = new Color32(0x1E, 0x1E, 0x24, 0xFF);

        [Header("Zoom")]
        [SerializeField, Range(1, 19)] private int minZoom = 13;
        [SerializeField, Range(1, 19)] private int maxZoom = 18;
        [SerializeField] private float wheelZoomStep = 0.5f;

        [Header("Pannable area (decimal degrees)")]
        [SerializeField] private double south = 41.255;
        [SerializeField] private double north = 41.295;
        [SerializeField] private double west = 1.940;
        [SerializeField] private double east = 2.030;

        private readonly Dictionary<string, RawImage> visibleTiles = new Dictionary<string, RawImage>();
        private readonly Stack<RawImage> tilePool = new Stack<RawImage>();
        private readonly List<string> tilesToRelease = new List<string>();
        private readonly List<PlacedMarker> markers = new List<PlacedMarker>();
        private readonly Dictionary<int, Vector2> activePointers = new Dictionary<int, Vector2>();

        private IMapTileSource tileSource;
        private RectTransform viewport;
        private Canvas rootCanvas;
        private double centerX, centerY;
        private double zoom;
        private float previousPinchDistance;
        private bool needsRedraw;
        private bool draggedSincePointerDown;
        private bool hasUserLocation;
        private double userX, userY;

        /// <summary>Raised when the map itself (not a marker) is clicked without dragging.</summary>
        public event Action BackgroundClicked;

        private double WorldSize => tileSize * Math.Pow(2, zoom);

        private void Awake()
        {
            viewport = (RectTransform)transform;
            rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
            userLocationMarker.gameObject.SetActive(false); // shown once a location arrives
        }

        public void Initialize(IMapTileSource source, GeoCoordinate center, double initialZoom)
        {
            tileSource = source ?? throw new ArgumentNullException(nameof(source));
            zoom = Math.Max(minZoom, Math.Min(maxZoom, initialZoom));
            (centerX, centerY) = WebMercator.ToNormalized(center);
            ClampCenter();
            needsRedraw = true;
        }

        /// <summary>Places one marker per restaurant; restaurants with a menu use the highlight color.</summary>
        public void ShowMarkers(IReadOnlyList<Restaurant> restaurants, Action<Restaurant> onMarkerClicked)
        {
            foreach (PlacedMarker placed in markers)
                Destroy(placed.Marker.gameObject);
            markers.Clear();

            foreach (Restaurant restaurant in restaurants)
            {
                MapMarker marker = Instantiate(markerPrefab, markerLayer);
                marker.Bind(restaurant.Name, restaurant.HasMenu ? highlightedMarkerColor : markerColor,
                    () => onMarkerClicked(restaurant));
                (double x, double y) = WebMercator.ToNormalized(restaurant.Location);
                markers.Add(new PlacedMarker(restaurant, marker, x, y));
            }

            needsRedraw = true;
        }

        /// <summary>Enlarges the marker of <paramref name="restaurant"/>; null deselects all.</summary>
        public void SetSelectedMarker(Restaurant restaurant)
        {
            foreach (PlacedMarker placed in markers)
                placed.Marker.SetSelected(placed.Restaurant == restaurant);
        }

        /// <summary>Centers the map on <paramref name="location"/> at the given zoom.</summary>
        public void FocusOn(GeoCoordinate location, double newZoom)
        {
            zoom = Math.Max(minZoom, Math.Min(maxZoom, newZoom));
            (centerX, centerY) = WebMercator.ToNormalized(location);
            ClampCenter();
            needsRedraw = true;
        }

        /// <summary>Centers the map on <paramref name="location"/> keeping the current zoom.</summary>
        public void CenterOn(GeoCoordinate location) => FocusOn(location, zoom);

        /// <summary>
        /// Centers the map between two points with the largest zoom that shows both,
        /// leaving <paramref name="margin"/> canvas units free around them.
        /// </summary>
        public void FitToShow(GeoCoordinate first, GeoCoordinate second, float margin)
        {
            (double x1, double y1) = WebMercator.ToNormalized(first);
            (double x2, double y2) = WebMercator.ToNormalized(second);
            Rect area = viewport.rect;
            double usableWidth = Math.Max(1, area.width - 2 * margin);
            double usableHeight = Math.Max(1, area.height - 2 * margin);

            // At zoom z the world measures tileSize * 2^z, so the span fits when span * tileSize * 2^z <= usable size.
            double spanX = Math.Max(1e-9, Math.Abs(x2 - x1));
            double spanY = Math.Max(1e-9, Math.Abs(y2 - y1));
            double fitZoom = Math.Min(Math.Log(usableWidth / (spanX * tileSize), 2), Math.Log(usableHeight / (spanY * tileSize), 2));

            zoom = Math.Max(minZoom, Math.Min(maxZoom, fitZoom));
            centerX = (x1 + x2) / 2;
            centerY = (y1 + y2) / 2;
            ClampCenter();
            needsRedraw = true;
        }

        public void SetUserLocation(GeoCoordinate location)
        {
            (userX, userY) = WebMercator.ToNormalized(location);
            hasUserLocation = true;
            userLocationMarker.gameObject.SetActive(true);
            needsRedraw = true;
        }

        private void LateUpdate()
        {
            if (!needsRedraw || tileSource == null)
                return;
            needsRedraw = false;
            DrawTiles();
            PlaceMarkers();
        }

        private void OnRectTransformDimensionsChange() => needsRedraw = true;

        // ---------- Drawing ----------

        private void DrawTiles()
        {
            // Tiles come from the nearest whole zoom level and are scaled for fractional zoom.
            int tileZoom = (int)Math.Round(zoom);
            int tilesPerSide = 1 << tileZoom;
            float shownTileSize = (float)(tileSize * Math.Pow(2, zoom - tileZoom));

            double centerTileX = centerX * tilesPerSide;
            double centerTileY = centerY * tilesPerSide;
            Rect area = viewport.rect;
            double halfWidthInTiles = area.width / 2 / shownTileSize;
            double halfHeightInTiles = area.height / 2 / shownTileSize;

            int minX = Math.Max(0, (int)Math.Floor(centerTileX - halfWidthInTiles));
            int maxX = Math.Min(tilesPerSide - 1, (int)Math.Floor(centerTileX + halfWidthInTiles));
            int minY = Math.Max(0, (int)Math.Floor(centerTileY - halfHeightInTiles));
            int maxY = Math.Min(tilesPerSide - 1, (int)Math.Floor(centerTileY + halfHeightInTiles));

            var neededKeys = new HashSet<string>();
            for (int x = minX; x <= maxX; x++)
            for (int y = minY; y <= maxY; y++)
            {
                string key = $"{tileZoom}/{x}/{y}";
                neededKeys.Add(key);

                if (!visibleTiles.TryGetValue(key, out RawImage image))
                {
                    image = GetTileImage();
                    visibleTiles.Add(key, image);
                    RequestTexture(image, key, tileZoom, x, y);
                }

                // One extra unit hides hairline gaps between neighbouring tiles.
                image.rectTransform.sizeDelta = new Vector2(shownTileSize + 1, shownTileSize + 1);
                image.rectTransform.anchoredPosition = new Vector2(
                    (float)((x - centerTileX) * shownTileSize),
                    (float)(-(y - centerTileY) * shownTileSize));
            }

            tilesToRelease.Clear();
            foreach (string key in visibleTiles.Keys)
                if (!neededKeys.Contains(key))
                    tilesToRelease.Add(key);
            foreach (string key in tilesToRelease)
            {
                ReleaseTileImage(visibleTiles[key]);
                visibleTiles.Remove(key);
            }
        }

        private void RequestTexture(RawImage image, string key, int tileZoom, int x, int y)
        {
            tileSource.RequestTile(tileZoom, x, y, texture =>
            {
                // The tile may have scrolled away, or its image reused for another tile, while downloading.
                if (visibleTiles.TryGetValue(key, out RawImage current) && current == image)
                {
                    image.texture = texture;
                    image.color = Color.white;
                }
            });
        }

        private void PlaceMarkers()
        {
            double worldSize = WorldSize;
            if (hasUserLocation)
                userLocationMarker.anchoredPosition = new Vector2(
                    (float)((userX - centerX) * worldSize),
                    (float)(-(userY - centerY) * worldSize));

            foreach (PlacedMarker placed in markers)
            {
                placed.Marker.RectTransform.anchoredPosition = new Vector2(
                    (float)((placed.X - centerX) * worldSize),
                    (float)(-(placed.Y - centerY) * worldSize));
            }
        }

        private RawImage GetTileImage()
        {
            RawImage image;
            if (tilePool.Count > 0)
            {
                image = tilePool.Pop();
                image.gameObject.SetActive(true);
            }
            else
            {
                var tileObject = new GameObject("Tile", typeof(RectTransform), typeof(RawImage));
                tileObject.transform.SetParent(tileLayer, false);
                image = tileObject.GetComponent<RawImage>();
                image.raycastTarget = false;
                RectTransform rect = image.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0f, 1f); // top-left corner, like tile coordinates
            }

            image.texture = null;
            image.color = Color.clear; // invisible until its image arrives
            return image;
        }

        private void ReleaseTileImage(RawImage image)
        {
            image.texture = null;
            image.gameObject.SetActive(false);
            tilePool.Push(image);
        }

        // ---------- Input ----------

        public void OnPointerDown(PointerEventData eventData)
        {
            activePointers[eventData.pointerId] = eventData.position;
            draggedSincePointerDown = false;
            if (activePointers.Count == 2)
                previousPinchDistance = PinchDistance();
        }

        public void OnPointerUp(PointerEventData eventData) => activePointers.Remove(eventData.pointerId);

        public void OnBeginDrag(PointerEventData eventData) => draggedSincePointerDown = true;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!draggedSincePointerDown)
                BackgroundClicked?.Invoke();
        }

        // A drag that starts on a marker sends its pointer-up to the marker, so the pointer is also released here.
        public void OnEndDrag(PointerEventData eventData) => activePointers.Remove(eventData.pointerId);

        public void OnDrag(PointerEventData eventData)
        {
            activePointers[eventData.pointerId] = eventData.position;

            if (activePointers.Count >= 2)
            {
                float distance = PinchDistance();
                if (previousPinchDistance > 0f && distance > 0f)
                    ZoomAround(PinchMidpoint(), zoom + Math.Log(distance / previousPinchDistance, 2));
                previousPinchDistance = distance;
                return;
            }

            Vector2 delta = eventData.delta / rootCanvas.scaleFactor;
            double worldSize = WorldSize;
            centerX -= delta.x / worldSize;
            centerY += delta.y / worldSize;
            ClampCenter();
            needsRedraw = true;
        }

        public void OnScroll(PointerEventData eventData)
        {
            if (Mathf.Approximately(eventData.scrollDelta.y, 0f))
                return;
            ZoomAround(eventData.position, zoom + Math.Sign(eventData.scrollDelta.y) * wheelZoomStep);
        }

        /// <summary>Changes the zoom while keeping the map point under <paramref name="screenPoint"/> in place.</summary>
        private void ZoomAround(Vector2 screenPoint, double newZoom)
        {
            newZoom = Math.Max(minZoom, Math.Min(maxZoom, newZoom));
            if (Math.Abs(newZoom - zoom) < 1e-6)
                return;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(viewport, screenPoint, null, out Vector2 local);
            local -= viewport.rect.center;

            double oldWorldSize = WorldSize;
            double pointX = centerX + local.x / oldWorldSize;
            double pointY = centerY - local.y / oldWorldSize;

            zoom = newZoom;
            double newWorldSize = WorldSize;
            centerX = pointX - local.x / newWorldSize;
            centerY = pointY + local.y / newWorldSize;
            ClampCenter();
            needsRedraw = true;
        }

        private float PinchDistance()
        {
            using (var enumerator = activePointers.Values.GetEnumerator())
            {
                enumerator.MoveNext();
                Vector2 first = enumerator.Current;
                enumerator.MoveNext();
                return Vector2.Distance(first, enumerator.Current);
            }
        }

        private Vector2 PinchMidpoint()
        {
            using (var enumerator = activePointers.Values.GetEnumerator())
            {
                enumerator.MoveNext();
                Vector2 first = enumerator.Current;
                enumerator.MoveNext();
                return (first + enumerator.Current) / 2f;
            }
        }

        private void ClampCenter()
        {
            (double minX, double minY) = WebMercator.ToNormalized(new GeoCoordinate(north, west));
            (double maxX, double maxY) = WebMercator.ToNormalized(new GeoCoordinate(south, east));
            centerX = Math.Max(minX, Math.Min(maxX, centerX));
            centerY = Math.Max(minY, Math.Min(maxY, centerY));
        }

        private readonly struct PlacedMarker
        {
            public readonly Restaurant Restaurant;
            public readonly MapMarker Marker;
            public readonly double X;
            public readonly double Y;

            public PlacedMarker(Restaurant restaurant, MapMarker marker, double x, double y)
            {
                Restaurant = restaurant;
                Marker = marker;
                X = x;
                Y = y;
            }
        }
    }
}
