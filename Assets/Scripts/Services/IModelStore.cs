using System;

namespace C2Eat.Services
{
    /// <summary>
    /// 3D models uploaded by the restaurant, one per dish, replacing the dish's placeholder.
    /// Today they are stored on this device; a cloud store can implement the same interface.
    /// </summary>
    public interface IModelStore
    {
        bool TryGetModel(string dishId, out StoredModel model);

        /// <summary>Copies a .glb file into the store as the model of <paramref name="dishId"/>, with scale 1.</summary>
        /// <exception cref="InvalidModelFileException">The file does not exist or is not a GLB.</exception>
        void SaveModel(string dishId, string sourceFilePath);

        /// <summary>Changes the display scale of an uploaded model (1 = size as scanned).</summary>
        void SetScale(string dishId, float scale);

        /// <summary>Deletes the uploaded model so the placeholder is used again.</summary>
        void RemoveModel(string dishId);

        /// <summary>Raised with the dish id after a model is saved, rescaled or removed.</summary>
        event Action<string> ModelChanged;
    }

    public readonly struct StoredModel
    {
        public string FilePath { get; }
        public float Scale { get; }

        public StoredModel(string filePath, float scale)
        {
            FilePath = filePath;
            Scale = scale;
        }
    }

    public sealed class InvalidModelFileException : Exception
    {
        public InvalidModelFileException(string message) : base(message) { }
    }
}
