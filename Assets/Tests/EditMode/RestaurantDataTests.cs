using System;
using C2Eat.Data;
using C2Eat.Domain;
using C2Eat.Services;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace C2Eat.Tests.EditMode
{
    public class RestaurantDataTests
    {
        private const string MenuDatabasePath = "Assets/Data/MenuDatabase.asset";

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Restaurant_WithoutId_Throws(string id)
        {
            Assert.Throws<ArgumentException>(() => new Restaurant(id, "Name"));
        }

        [Test]
        public void Restaurant_WithoutName_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Restaurant("id", " "));
        }

        [Test]
        public void SelectionService_StoresSelectedRestaurant()
        {
            var service = new RestaurantSelectionService();
            var restaurant = new Restaurant("r1", "Test");

            Assert.IsFalse(service.HasSelection);
            service.Select(restaurant);

            Assert.IsTrue(service.HasSelection);
            Assert.AreSame(restaurant, service.SelectedRestaurant);
        }

        [Test]
        public void SelectionService_RejectsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new RestaurantSelectionService().Select(null));
        }

        [Test]
        public void Repository_MapsDefinitionsToRestaurants()
        {
            MenuDatabase database = CreateDatabase(CreateDefinition("r1", "First"), CreateDefinition("r2", "Second"));

            var restaurants = new ScriptableObjectMenuRepository(database).GetRestaurants();

            Assert.AreEqual(2, restaurants.Count);
            Assert.AreEqual("r1", restaurants[0].Id);
            Assert.AreEqual("Second", restaurants[1].Name);
        }

        [Test]
        public void Repository_DuplicateIds_Throws()
        {
            MenuDatabase database = CreateDatabase(CreateDefinition("r1", "First"), CreateDefinition("r1", "Copy"));

            Assert.Throws<InvalidOperationException>(() => new ScriptableObjectMenuRepository(database).GetRestaurants());
        }

        [Test]
        public void Repository_EmptyEntry_Throws()
        {
            MenuDatabase database = CreateDatabase(CreateDefinition("r1", "First"), null);

            Assert.Throws<InvalidOperationException>(() => new ScriptableObjectMenuRepository(database).GetRestaurants());
        }

        [Test]
        public void ProjectMenuDatabase_ContainsEetacDiningHall()
        {
            var database = AssetDatabase.LoadAssetAtPath<MenuDatabase>(MenuDatabasePath);
            Assert.IsNotNull(database, $"Missing {MenuDatabasePath}");

            var restaurants = new ScriptableObjectMenuRepository(database).GetRestaurants();

            Assert.That(restaurants, Has.Some.Matches<Restaurant>(r => r.Name == "EETAC dining hall"));
        }

        private static RestaurantDefinition CreateDefinition(string id, string name)
        {
            var definition = ScriptableObject.CreateInstance<RestaurantDefinition>();
            definition.Configure(id, name);
            return definition;
        }

        private static MenuDatabase CreateDatabase(params RestaurantDefinition[] definitions)
        {
            var database = ScriptableObject.CreateInstance<MenuDatabase>();
            database.name = "TestDatabase";
            database.SetRestaurants(definitions);
            return database;
        }

        [TearDown]
        public void DestroyTemporaryAssets()
        {
            foreach (var asset in Resources.FindObjectsOfTypeAll<RestaurantDefinition>())
                if (!EditorUtility.IsPersistent(asset)) Object.DestroyImmediate(asset);
            foreach (var asset in Resources.FindObjectsOfTypeAll<MenuDatabase>())
                if (!EditorUtility.IsPersistent(asset)) Object.DestroyImmediate(asset);
        }
    }
}
