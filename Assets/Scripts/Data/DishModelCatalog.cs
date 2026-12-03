using System;
using System.Collections.Generic;
using C2Eat.Services;
using UnityEngine;

namespace C2Eat.Data
{
    /// <summary>
    /// Maps each dish model key to the prefab displayed in AR.
    /// </summary>
    [CreateAssetMenu(fileName = "DishModelCatalog", menuName = "C2Eat/Dish Model Catalog")]
    public sealed class DishModelCatalog : ScriptableObject, IDishModelProvider
    {
        [Serializable]
        public struct Entry
        {
            public string modelKey;
            public GameObject prefab;
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();

        public IReadOnlyList<Entry> Entries => entries;

        public bool TryGetModelPrefab(string modelKey, out GameObject prefab)
        {
            foreach (Entry entry in entries)
            {
                if (entry.modelKey == modelKey && entry.prefab != null)
                {
                    prefab = entry.prefab;
                    return true;
                }
            }

            prefab = null;
            return false;
        }

        internal void SetEntries(IEnumerable<Entry> newEntries)
        {
            entries = new List<Entry>(newEntries);
        }
    }
}
