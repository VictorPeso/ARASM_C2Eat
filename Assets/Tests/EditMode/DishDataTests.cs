using System;
using System.Collections.Generic;
using System.Linq;
using C2Eat.Data;
using C2Eat.Domain;
using C2Eat.Services;
using C2Eat.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace C2Eat.Tests.EditMode
{
    public class DishDataTests
    {
        private const string MenuDatabasePath = "Assets/Data/MenuDatabase.asset";
        private const string CatalogPath = "Assets/Data/DishModelCatalog.asset";

        private readonly List<Object> temporaryAssets = new List<Object>();

        [TearDown]
        public void DestroyTemporaryAssets()
        {
            foreach (Object asset in temporaryAssets)
                Object.DestroyImmediate(asset);
            temporaryAssets.Clear();
        }

        [Test]
        public void Dish_WithNegativePrice_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Dish("d", "Dish", DishCategory.Starter, -1m, "model"));
        }

        [Test]
        public void Dish_WithoutModelKey_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Dish("d", "Dish", DishCategory.Starter, 1m, ""));
        }

        [Test]
        public void DishDefinition_RoundsPriceToCents()
        {
            Dish dish = CreateDish("paella", 12.9f).ToDomain();
            Assert.AreEqual(12.90m, dish.Price);
        }

        [Test]
        public void Repository_ReturnsDishesOfRestaurantInOrder()
        {
            var repository = new ScriptableObjectMenuRepository(CreateDatabase(CreateDish("a", 1f), CreateDish("b", 2f)));

            IReadOnlyList<Dish> dishes = repository.GetDishes("r1");

            CollectionAssert.AreEqual(new[] { "a", "b" }, dishes.Select(d => d.Id));
        }

        [Test]
        public void Repository_UnknownRestaurant_Throws()
        {
            var repository = new ScriptableObjectMenuRepository(CreateDatabase(CreateDish("a", 1f)));
            Assert.Throws<KeyNotFoundException>(() => repository.GetDishes("missing"));
        }

        [Test]
        public void Repository_DuplicateDishIds_Throws()
        {
            var repository = new ScriptableObjectMenuRepository(CreateDatabase(CreateDish("a", 1f), CreateDish("a", 2f)));
            Assert.Throws<InvalidOperationException>(() => repository.GetDishes("r1"));
        }

        [Test]
        public void Repository_EmptyDishEntry_Throws()
        {
            var repository = new ScriptableObjectMenuRepository(CreateDatabase(CreateDish("a", 1f), null));
            Assert.Throws<InvalidOperationException>(() => repository.GetRestaurants());
        }

        [Test]
        public void SelectionService_NotifiesSelectAndClear()
        {
            var service = new DishSelectionService();
            var dish = new Dish("d", "Dish", DishCategory.Dessert, 1m, "model");
            var notifications = new List<Dish>();
            service.SelectionChanged += notifications.Add;

            service.Select(dish);
            service.Select(dish); // same dish: no second notification
            service.Clear();

            CollectionAssert.AreEqual(new[] { dish, null }, notifications);
            Assert.IsFalse(service.HasSelection);
        }

        [Test]
        public void Catalog_ResolvesKnownKeyOnly()
        {
            var prefab = new GameObject("Model");
            temporaryAssets.Add(prefab);
            var catalog = ScriptableObject.CreateInstance<DishModelCatalog>();
            temporaryAssets.Add(catalog);
            catalog.SetEntries(new[] { new DishModelCatalog.Entry { modelKey = "known", prefab = prefab } });

            Assert.IsTrue(catalog.TryGetModelPrefab("known", out GameObject found));
            Assert.AreSame(prefab, found);
            Assert.IsFalse(catalog.TryGetModelPrefab("unknown", out _));
        }

        [Test]
        public void ProjectData_EetacHasOneDishPerCategory()
        {
            var repository = new ScriptableObjectMenuRepository(LoadAsset<MenuDatabase>(MenuDatabasePath));

            IReadOnlyList<Dish> dishes = repository.GetDishes("eetac-dining-hall");

            Assert.AreEqual(3, dishes.Count);
            CollectionAssert.AreEquivalent(
                new[] { DishCategory.Starter, DishCategory.MainCourse, DishCategory.Dessert },
                dishes.Select(d => d.Category));
        }

        [Test]
        public void ProjectData_EveryDishHasAModelInTheCatalog()
        {
            var repository = new ScriptableObjectMenuRepository(LoadAsset<MenuDatabase>(MenuDatabasePath));
            var catalog = LoadAsset<DishModelCatalog>(CatalogPath);

            foreach (Restaurant restaurant in repository.GetRestaurants())
            foreach (Dish dish in repository.GetDishes(restaurant.Id))
                Assert.IsTrue(catalog.TryGetModelPrefab(dish.ModelKey, out _),
                    $"{restaurant.Name} / {dish.Name}: model key '{dish.ModelKey}' is not in the catalog.");
        }

        [Test]
        public void ProjectData_CatalogKeysAreUnique()
        {
            var catalog = LoadAsset<DishModelCatalog>(CatalogPath);
            var duplicates = catalog.Entries.GroupBy(e => e.modelKey).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            CollectionAssert.IsEmpty(duplicates, "Duplicate model keys in the catalog.");
        }

        [Test]
        public void Dish_WithoutDetails_HasEmptyDescriptionAndAllergens()
        {
            var dish = new Dish("d", "Dish", DishCategory.Starter, 1m, "model");

            Assert.AreEqual(string.Empty, dish.Description);
            CollectionAssert.IsEmpty(dish.Allergens);
        }

        [Test]
        public void Dish_AllergensAreUniqueAndOrdered()
        {
            var dish = new Dish("d", "Dish", DishCategory.Starter, 1m, "model", " Tasty ",
                new[] { Allergen.Molluscs, Allergen.Gluten, Allergen.Molluscs });

            Assert.AreEqual("Tasty", dish.Description);
            CollectionAssert.AreEqual(new[] { Allergen.Gluten, Allergen.Molluscs }, dish.Allergens);
        }

        [Test]
        public void Definition_PassesDescriptionAndAllergensToTheDish()
        {
            DishDefinition definition = CreateDish("a", 1f);
            definition.Configure("a", "A", DishCategory.Dessert, 1f, "model", "Sweet", Allergen.Milk);

            Dish dish = definition.ToDomain();

            Assert.AreEqual("Sweet", dish.Description);
            CollectionAssert.AreEqual(new[] { Allergen.Milk }, dish.Allergens);
        }

        [Test]
        public void ProjectData_EveryDishHasADescription()
        {
            var repository = new ScriptableObjectMenuRepository(LoadAsset<MenuDatabase>(MenuDatabasePath));

            foreach (Dish dish in repository.GetDishes("eetac-dining-hall"))
                Assert.IsNotEmpty(dish.Description, dish.Name);
        }

        [Test]
        public void ProjectData_EveryAllergenHasItsOwnIcon()
        {
            var icons = LoadAsset<AllergenIconSet>("Assets/Data/AllergenIcons.asset");
            var all = (Allergen[])Enum.GetValues(typeof(Allergen));

            Assert.AreEqual(14, all.Length);
            foreach (Allergen allergen in all)
                Assert.IsNotNull(icons.GetIcon(allergen), allergen.ToString());
            CollectionAssert.AllItemsAreUnique(all.Select(icons.GetIcon));
        }

        private static T LoadAsset<T>(string path) where T : Object
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            Assert.IsNotNull(asset, $"Missing {path}");
            return asset;
        }

        private DishDefinition CreateDish(string id, float price)
        {
            var dish = ScriptableObject.CreateInstance<DishDefinition>();
            dish.Configure(id, id.ToUpperInvariant(), DishCategory.MainCourse, price, id + "-model");
            temporaryAssets.Add(dish);
            return dish;
        }

        private MenuDatabase CreateDatabase(params DishDefinition[] dishes)
        {
            var restaurant = ScriptableObject.CreateInstance<RestaurantDefinition>();
            restaurant.Configure("r1", "Restaurant", "Test", 41.0, 2.0);
            restaurant.SetDishes(dishes);
            temporaryAssets.Add(restaurant);

            var database = ScriptableObject.CreateInstance<MenuDatabase>();
            database.name = "TestDatabase";
            database.SetRestaurants(new[] { restaurant });
            temporaryAssets.Add(database);
            return database;
        }
    }
}
