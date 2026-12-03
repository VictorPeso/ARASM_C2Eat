using System;
using C2Eat.Domain;
using UnityEngine;

namespace C2Eat.Data
{
    /// <summary>
    /// Editable dish data stored as a Unity asset.
    /// </summary>
    [CreateAssetMenu(fileName = "Dish", menuName = "C2Eat/Dish Definition")]
    public sealed class DishDefinition : ScriptableObject
    {
        [Tooltip("Stable unique identifier within the restaurant, e.g. 'paella'. Do not change once in use.")]
        [SerializeField] private string id;

        [SerializeField] private string displayName;
        [SerializeField] private DishCategory category;

        [Tooltip("Price in euros, e.g. 12.90")]
        [Min(0)]
        [SerializeField] private float price;

        [Tooltip("Key of the 3D model in the Dish Model Catalog.")]
        [SerializeField] private string modelKey;

        public Dish ToDomain() =>
            new Dish(id, displayName, category, Math.Round((decimal)price, 2), modelKey);

        internal void Configure(string newId, string newDisplayName, DishCategory newCategory, float newPrice, string newModelKey)
        {
            id = newId;
            displayName = newDisplayName;
            category = newCategory;
            price = newPrice;
            modelKey = newModelKey;
        }
    }
}
