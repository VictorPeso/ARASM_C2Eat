using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using C2Eat.Domain;
using UnityEngine;

namespace C2Eat.Services
{
    /// <summary>
    /// <see cref="IMenuStore"/> that keeps the restaurant's changes in a JSON file on the local disk.
    /// The original menu is never modified: saved dishes replace originals with the same id, the rest
    /// are appended in the order they were added, and removed originals are only hidden. The file is re-read on every query, so a change that
    /// could not be written is never shown as saved.
    /// </summary>
    public sealed class LocalMenuStore : IMenuStore
    {
        /// <summary>File name under the app's persistent data folder.</summary>
        public const string DefaultFileName = "menu.json";

        /// <summary>Model key of dishes added by the restaurant, until a GLB is uploaded.</summary>
        public const string GenericModelKey = "generic-dish";

        private readonly IMenuRepository originalMenu;
        private readonly string filePath;

        public LocalMenuStore(IMenuRepository originalMenu, string filePath)
        {
            this.originalMenu = originalMenu ?? throw new ArgumentNullException(nameof(originalMenu));
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A file path is required.", nameof(filePath));
            this.filePath = filePath;
        }

        public IReadOnlyList<Restaurant> GetRestaurants() => originalMenu.GetRestaurants();

        public IReadOnlyList<Dish> GetDishes(string restaurantId)
        {
            var dishes = new List<Dish>(originalMenu.GetDishes(restaurantId));
            SavedMenu menu = Read().restaurants.Find(r => r.restaurantId == restaurantId);
            if (menu == null)
                return dishes;

            dishes.RemoveAll(d => menu.removedDishIds.Contains(d.Id));
            foreach (SavedDish savedDish in menu.dishes)
            {
                if (!savedDish.TryToDomain(out Dish dish))
                {
                    Debug.LogWarning($"[C2Eat] Saved dish '{savedDish.id}' is damaged and will be ignored.");
                    continue;
                }

                int index = dishes.FindIndex(d => d.Id == dish.Id);
                if (index >= 0)
                    dishes[index] = dish;
                else
                    dishes.Add(dish);
            }

            return dishes;
        }

        public Dish AddDish(string restaurantId, DishDetails details)
        {
            originalMenu.GetDishes(restaurantId); // throws for an unknown restaurant
            return Save(restaurantId, "dish-" + Guid.NewGuid().ToString("N"), GenericModelKey, details);
        }

        public Dish UpdateDish(string restaurantId, string dishId, DishDetails details)
        {
            Dish current = FindDish(restaurantId, dishId);
            return Save(restaurantId, current.Id, current.ModelKey, details);
        }

        public void RemoveDish(string restaurantId, string dishId)
        {
            FindDish(restaurantId, dishId); // throws if it does not exist

            SavedMenus saved = Read();
            SavedMenu menu = GetOrAddMenu(saved, restaurantId);
            menu.dishes.RemoveAll(d => d.id == dishId);
            if (IsOriginal(restaurantId, dishId))
                menu.removedDishIds.Add(dishId);
            Write(saved);
        }

        public bool HasOriginalDishChanges(string restaurantId)
        {
            SavedMenu menu = Read().restaurants.Find(r => r.restaurantId == restaurantId);
            return menu != null
                && (menu.removedDishIds.Count > 0 || menu.dishes.Exists(d => IsOriginal(restaurantId, d.id)));
        }

        public void RestoreOriginalDishes(string restaurantId)
        {
            SavedMenus saved = Read();
            SavedMenu menu = GetOrAddMenu(saved, restaurantId);
            menu.removedDishIds.Clear();
            menu.dishes.RemoveAll(d => IsOriginal(restaurantId, d.id));
            Write(saved);
        }

        private bool IsOriginal(string restaurantId, string dishId) =>
            originalMenu.GetDishes(restaurantId).Any(d => d.Id == dishId);

        private Dish FindDish(string restaurantId, string dishId) =>
            GetDishes(restaurantId).FirstOrDefault(d => d.Id == dishId)
                ?? throw new KeyNotFoundException($"Restaurant '{restaurantId}' has no dish '{dishId}'.");

        private static SavedMenu GetOrAddMenu(SavedMenus saved, string restaurantId)
        {
            SavedMenu menu = saved.restaurants.Find(r => r.restaurantId == restaurantId);
            if (menu == null)
            {
                menu = new SavedMenu { restaurantId = restaurantId };
                saved.restaurants.Add(menu);
            }

            return menu;
        }

        private Dish Save(string restaurantId, string dishId, string modelKey, DishDetails details)
        {
            if (details == null)
                throw new ArgumentNullException(nameof(details));

            var dish = new Dish(dishId, details.Name, details.Category, details.Price, modelKey, details.Description, details.Allergens);

            SavedMenus saved = Read();
            SavedMenu menu = GetOrAddMenu(saved, restaurantId);
            int index = menu.dishes.FindIndex(d => d.id == dishId);
            if (index >= 0)
                menu.dishes[index] = new SavedDish(dish);
            else
                menu.dishes.Add(new SavedDish(dish));

            Write(saved);
            return dish;
        }

        private SavedMenus Read()
        {
            if (!File.Exists(filePath))
                return new SavedMenus();

            try
            {
                return JsonUtility.FromJson<SavedMenus>(File.ReadAllText(filePath)) ?? new SavedMenus();
            }
            catch (ArgumentException exception) // malformed JSON
            {
                Debug.LogWarning($"[C2Eat] Saved menu is damaged; showing the original menu: {exception.Message}");
                return new SavedMenus();
            }
        }

        private void Write(SavedMenus saved)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(filePath)));
            File.WriteAllText(filePath, JsonUtility.ToJson(saved, prettyPrint: true));
        }

        [Serializable]
        private sealed class SavedMenus
        {
            public List<SavedMenu> restaurants = new List<SavedMenu>();
        }

        [Serializable]
        private sealed class SavedMenu
        {
            public string restaurantId;
            public List<SavedDish> dishes = new List<SavedDish>();
            public List<string> removedDishIds = new List<string>(); // originals only
        }

        [Serializable]
        private sealed class SavedDish
        {
            public string id;
            public string name;
            public DishCategory category;
            public string price; // text: JsonUtility cannot store decimals
            public string modelKey;
            public string description;
            public List<Allergen> allergens = new List<Allergen>();

            public SavedDish(Dish dish)
            {
                id = dish.Id;
                name = dish.Name;
                category = dish.Category;
                price = dish.Price.ToString(CultureInfo.InvariantCulture);
                modelKey = dish.ModelKey;
                description = dish.Description;
                allergens = new List<Allergen>(dish.Allergens);
            }

            public bool TryToDomain(out Dish dish)
            {
                dish = null;
                if (!decimal.TryParse(price, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsedPrice))
                    return false;

                try
                {
                    dish = new Dish(id, name, category, parsedPrice, modelKey, description, allergens);
                    return true;
                }
                catch (ArgumentException)
                {
                    return false;
                }
            }
        }
    }
}
