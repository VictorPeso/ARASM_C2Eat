using System;
using System.IO;
using System.Threading.Tasks;
using C2Eat.Domain;
using C2Eat.Services;
using GLTFast;
using UnityEngine;

namespace C2Eat.AR
{
    /// <summary>
    /// Creates the 3D model of a dish: the restaurant's uploaded GLB if there is one,
    /// otherwise (or if loading it fails) the placeholder prefab from the catalog.
    /// </summary>
    public sealed class DishModelFactory
    {
        private readonly IDishModelProvider placeholders;
        private readonly IModelStore uploadedModels;

        public DishModelFactory(IDishModelProvider placeholders, IModelStore uploadedModels)
        {
            this.placeholders = placeholders ?? throw new ArgumentNullException(nameof(placeholders));
            this.uploadedModels = uploadedModels ?? throw new ArgumentNullException(nameof(uploadedModels));
        }

        /// <summary>Creates the model under <paramref name="parent"/>; null if the dish has no model at all.</summary>
        public async Task<GameObject> CreateAsync(Dish dish, Transform parent)
        {
            if (uploadedModels.TryGetModel(dish.Id, out StoredModel stored))
            {
                GameObject uploaded = await LoadUploadedAsync(dish, stored, parent);
                if (uploaded != null)
                    return uploaded;
            }

            if (placeholders.TryGetModelPrefab(dish.ModelKey, out GameObject prefab))
                return UnityEngine.Object.Instantiate(prefab, parent, false);

            Debug.LogError($"[C2Eat] No 3D model for '{dish.ModelKey}' in the Dish Model Catalog.");
            return null;
        }

        private static async Task<GameObject> LoadUploadedAsync(Dish dish, StoredModel stored, Transform parent)
        {
            if (!File.Exists(stored.FilePath))
            {
                Debug.LogWarning($"[C2Eat] Uploaded model for {dish} is missing ({stored.FilePath}); showing the placeholder.");
                return null;
            }

            // The import owns the meshes, materials and textures; it is disposed when the model is destroyed.
            var import = new GltfImport();
            if (!await import.LoadFile(stored.FilePath) || parent == null) // parent gone: the scene was left
            {
                if (parent != null)
                    Debug.LogWarning($"[C2Eat] Could not load the uploaded model for {dish}; showing the placeholder.");
                import.Dispose();
                return null;
            }

            var root = new GameObject($"UploadedModel ({dish.Id})");
            root.transform.SetParent(parent, false);
            root.AddComponent<GltfImportOwner>().Own(import);
            var content = new GameObject("Content");
            content.transform.SetParent(root.transform, false);

            if (!await import.InstantiateMainSceneAsync(content.transform))
            {
                Debug.LogWarning($"[C2Eat] Could not create the uploaded model for {dish}; showing the placeholder.");
                if (root != null)
                    UnityEngine.Object.Destroy(root); // also disposes the import
                return null;
            }

            if (root == null)
                return null;

            if (!ModelNormalizer.PlaceOnBase(root.transform, content.transform))
                Debug.LogWarning($"[C2Eat] Uploaded model for {dish} has no meshes.");
            root.transform.localScale = Vector3.one * stored.Scale;

            Debug.Log($"[C2Eat] Uploaded model shown for {dish} (scale {stored.Scale:0.##}).");
            return root;
        }
    }
}
