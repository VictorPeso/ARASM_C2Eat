using UnityEngine;

namespace C2Eat.Services
{
    /// <summary>
    /// Resolves a dish's model key to the prefab shown in AR.
    /// Today a local catalog; later it could load models remotely (e.g. Addressables).
    /// </summary>
    public interface IDishModelProvider
    {
        bool TryGetModelPrefab(string modelKey, out GameObject prefab);
    }
}
