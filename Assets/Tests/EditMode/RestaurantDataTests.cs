using System;
using System.Linq;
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
        private static readonly GeoCoordinate Somewhere = new GeoCoordinate(41.27, 1.98);

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void Restaurant_WithoutId_Throws(string id)
        {
            Assert.Throws<ArgumentException>(() => new Restaurant(id, "Name", "Cuisine", Somewhere, true));
        }

        [Test]
        public void Restaurant_WithoutName_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Restaurant("id", " ", "Cuisine", Somewhere, true));
        }

        [Test]
        public void Restaurant_WithoutCuisine_Throws()
        {
            Assert.Throws<ArgumentException>(() => new Restaurant("id", "Name", "", Somewhere, true));
        }

        [Test]
        public void SelectionService_StoresSelectedRestaurant()
        {
            var service = new RestaurantSelectionService();
            var restaurant = new Restaurant("r1", "Test", "Cuisine", Somewhere, true);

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
            Assert.AreEqual(new GeoCoordinate(41.0, 2.0), restaurants[0].Location);
            Assert.IsFalse(restaurants[0].HasMenu, "A restaurant without dishes has no menu.");
        }

        [Test]
        public void Repository_InvalidCoordinates_Throws()
        {
            RestaurantDefinition definition = CreateDefinition("r1", "First");
            definition.Configure("r1", "First", "Cuisine", 120.0, 2.0);

            Assert.Throws<ArgumentOutOfRangeException>(() => new ScriptableObjectMenuRepository(CreateDatabase(definition)).GetRestaurants());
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

            Assert.That(restaurants, Has.Some.Matches<Restaurant>(r => r.Name == "EETAC dining hall" && r.HasMenu));
        }

        [Test]
        public void ProjectMenuDatabase_HasOnlyEetacEnterableAndSeveralMapRestaurants()
        {
            var database = AssetDatabase.LoadAssetAtPath<MenuDatabase>(MenuDatabasePath);
            var restaurants = new ScriptableObjectMenuRepository(database).GetRestaurants();

            Assert.That(restaurants.Count, Is.GreaterThanOrEqualTo(6));
            Assert.That(restaurants.Where(r => r.HasMenu).Select(r => r.Id), Is.EqualTo(new[] { "eetac-dining-hall" }));
        }

        [Test]
        public void ProjectMenuDatabase_RestaurantsAreInCastelldefels()
        {
            var database = AssetDatabase.LoadAssetAtPath<MenuDatabase>(MenuDatabasePath);

            foreach (Restaurant restaurant in new ScriptableObjectMenuRepository(database).GetRestaurants())
            {
                Assert.That(restaurant.Location.Latitude, Is.InRange(41.255, 41.295), restaurant.ToString());
                Assert.That(restaurant.Location.Longitude, Is.InRange(1.940, 2.030), restaurant.ToString());
            }
        }

        private static RestaurantDefinition CreateDefinition(string id, string name)
        {
            var definition = ScriptableObject.CreateInstance<RestaurantDefinition>();
            definition.Configure(id, name, "Cuisine", 41.0, 2.0);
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
