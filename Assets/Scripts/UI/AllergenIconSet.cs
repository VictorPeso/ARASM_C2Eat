using System;
using System.Collections.Generic;
using C2Eat.Domain;
using UnityEngine;

namespace C2Eat.UI
{
    /// <summary>
    /// Icon of each allergen.
    /// </summary>
    [CreateAssetMenu(fileName = "AllergenIcons", menuName = "C2Eat/Allergen Icon Set")]
    public sealed class AllergenIconSet : ScriptableObject
    {
        [Serializable]
        private struct Entry
        {
            public Allergen allergen;
            public Sprite icon;
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();

        /// <returns>The icon, or null if the set has none for this allergen.</returns>
        public Sprite GetIcon(Allergen allergen)
        {
            foreach (Entry entry in entries)
                if (entry.allergen == allergen)
                    return entry.icon;
            return null;
        }
    }
}
