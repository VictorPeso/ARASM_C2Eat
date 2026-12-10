using System;
using UnityEngine;

namespace C2Eat.Services
{
    /// <summary>
    /// Supplies map tile images in the standard z/x/y slippy-map scheme.
    /// </summary>
    public interface IMapTileSource
    {
        /// <summary>
        /// Requests a tile. <paramref name="onLoaded"/> runs on the main thread when the image is ready,
        /// possibly immediately if it is cached. It is not called if the tile cannot be loaded.
        /// The texture belongs to the source: do not destroy it.
        /// </summary>
        void RequestTile(int zoom, int x, int y, Action<Texture2D> onLoaded);
    }
}
