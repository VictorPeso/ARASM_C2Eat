using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using C2Eat.Data;
using C2Eat.Domain;
using C2Eat.Services;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace C2Eat.Tests.EditMode
{
    public class MenuEditingTests
    {
        private sealed class OriginalMenu : IMenuRepository
        {
            private readonly Dish[] dishes =
            {
                new Dish("salad", "Salad", DishCategory.Starter, 5m, "salad-model"),
                new Dish("paella", "Paella", DishCategory.MainCourse, 12.9m, "paella-model")
            };

            public IReadOnlyList<Restaurant> GetRestaurants() => new Restaurant[0];

            public IReadOnlyList<Dish> GetDishes(string restaurantId) =>
                restaurantId == "r1" ? dishes : throw new KeyNotFoundException();
        }

        private string folder;

        [SetUp]
        public void ChooseTemporaryFolder() =>
            folder = Path.Combine(Path.GetTempPath(), "C2EatTests", Path.GetRandomFileName());

        [TearDown]
        public void DeleteTemporaryFolder()
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }

        private string FilePath => Path.Combine(folder, "menu.json");

        private LocalMenuStore OpenStore() => new LocalMenuStore(new OriginalMenu(), FilePath);

        private static DishDetails Details(string name, string price = "9,95", params Allergen[] allergens)
        {
            Assert.AreEqual(DishDetailsError.None,
                DishDetails.TryCreate(name, DishCategory.Dessert, price, "Tasty", allergens, out DishDetails details));
            return details;
        }

        [Test]
        public void WithoutChanges_ShowsTheOriginalMenu()
        {
            CollectionAssert.AreEqual(new[] { "salad", "paella" }, OpenStore().GetDishes("r1").Select(d => d.Id));
            Assert.IsFalse(File.Exists(FilePath));
        }

        [Test]
        public void AddedDish_IsLastAndKeptAfterReopening()
        {
            Dish added = OpenStore().AddDish("r1", Details("Flan", "4,50", Allergen.Milk, Allergen.Eggs));

            IReadOnlyList<Dish> dishes = OpenStore().GetDishes("r1");
            Assert.AreEqual(3, dishes.Count);

            Dish reloaded = dishes[2];
            Assert.AreEqual(added.Id, reloaded.Id);
            Assert.AreEqual("Flan", reloaded.Name);
            Assert.AreEqual(DishCategory.Dessert, reloaded.Category);
            Assert.AreEqual(4.50m, reloaded.Price);
            Assert.AreEqual("Tasty", reloaded.Description);
            Assert.AreEqual(LocalMenuStore.GenericModelKey, reloaded.ModelKey);
            CollectionAssert.AreEqual(new[] { Allergen.Eggs, Allergen.Milk }, reloaded.Allergens);
        }

        [Test]
        public void AddedDishes_WithTheSameName_HaveDifferentIds()
        {
            LocalMenuStore store = OpenStore();
            Assert.AreNotEqual(store.AddDish("r1", Details("Flan")).Id, store.AddDish("r1", Details("Flan")).Id);
        }

        [Test]
        public void EditedOriginalDish_KeepsIdModelAndPlace()
        {
            OpenStore().UpdateDish("r1", "salad", Details("Greek Salad"));

            IReadOnlyList<Dish> dishes = OpenStore().GetDishes("r1");

            Assert.AreEqual(2, dishes.Count);
            Assert.AreEqual("salad", dishes[0].Id);
            Assert.AreEqual("Greek Salad", dishes[0].Name);
            Assert.AreEqual("salad-model", dishes[0].ModelKey);
        }

        [Test]
        public void UnknownRestaurantOrDish_Throws()
        {
            LocalMenuStore store = OpenStore();
            Assert.Throws<KeyNotFoundException>(() => store.AddDish("missing", Details("Flan")));
            Assert.Throws<KeyNotFoundException>(() => store.UpdateDish("r1", "missing", Details("Flan")));
        }

        [Test]
        public void RemovedDishes_StayRemovedAfterReopening()
        {
            LocalMenuStore store = OpenStore();
            Dish flan = store.AddDish("r1", Details("Flan"));
            store.UpdateDish("r1", "salad", Details("Greek Salad"));

            store.RemoveDish("r1", "salad");
            store.RemoveDish("r1", flan.Id);

            CollectionAssert.AreEqual(new[] { "paella" }, OpenStore().GetDishes("r1").Select(d => d.Id));
            Assert.Throws<KeyNotFoundException>(() => store.RemoveDish("r1", "salad"));
        }

        [Test]
        public void RestoringOriginalDishes_UndoesChangesAndKeepsAddedDishes()
        {
            LocalMenuStore store = OpenStore();
            store.AddDish("r1", Details("Flan"));
            Assert.IsFalse(store.HasOriginalDishChanges("r1"), "Added dishes are not changes to the originals");
            store.RemoveDish("r1", "salad");
            store.UpdateDish("r1", "paella", Details("Black Rice"));
            Assert.IsTrue(store.HasOriginalDishChanges("r1"));

            store.RestoreOriginalDishes("r1");

            CollectionAssert.AreEqual(new[] { "Salad", "Paella", "Flan" }, OpenStore().GetDishes("r1").Select(d => d.Name));
            Assert.IsFalse(store.HasOriginalDishChanges("r1"));
        }

        [Test]
        public void Cart_DropsTheDeletedDish()
        {
            var cart = new CartService();
            int changes = 0;
            cart.Add(new Dish("a", "A", DishCategory.Starter, 5m, "m"));
            cart.Add(new Dish("b", "B", DishCategory.Starter, 2m, "m"));
            cart.Changed += () => changes++;

            cart.RemoveDish("a");
            cart.RemoveDish("not-in-cart");

            Assert.AreEqual(2m, cart.Cart.Total);
            Assert.AreEqual(1, changes);
        }

        [Test]
        public void DamagedFile_ShowsTheOriginalMenu()
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(FilePath, "{ not json");
            LogAssert.Expect(LogType.Warning, new Regex("Saved menu is damaged"));

            Assert.AreEqual(2, OpenStore().GetDishes("r1").Count);
        }

        [TestCase("7.50", 7.50)]
        [TestCase("7,5", 7.5)]
        [TestCase(" €12 ", 12)]
        [TestCase("999,99", 999.99)]
        public void Price_AcceptsPointOrComma(string text, double expected)
        {
            Assert.AreEqual((decimal)expected, Details("Dish", text).Price);
        }

        [TestCase("")]
        [TestCase("abc")]
        [TestCase("-3")]
        [TestCase("1.234")]
        [TestCase("1.234,50")]
        [TestCase("1000")]
        public void Price_RejectsAnythingElse(string text)
        {
            Assert.AreEqual(DishDetailsError.PriceInvalid,
                DishDetails.TryCreate("Dish", DishCategory.Starter, text, "", null, out DishDetails details));
            Assert.IsNull(details);
        }

        [Test]
        public void NameAndDescription_AreChecked()
        {
            Assert.AreEqual(DishDetailsError.NameMissing,
                DishDetails.TryCreate("  ", DishCategory.Starter, "1", "", null, out _));
            Assert.AreEqual(DishDetailsError.NameTooLong,
                DishDetails.TryCreate(new string('a', 41), DishCategory.Starter, "1", "", null, out _));
            Assert.AreEqual(DishDetailsError.DescriptionTooLong,
                DishDetails.TryCreate("Dish", DishCategory.Starter, "1", new string('a', 201), null, out _));
        }

        [Test]
        public void Cart_ShowsTheEditedDish()
        {
            var cart = new CartService();
            var original = new Dish("a", "Old", DishCategory.Starter, 5m, "m");
            cart.Add(original);
            cart.Add(original);

            cart.UpdateDish(new Dish("a", "New", DishCategory.Starter, 6m, "m"));

            Assert.AreEqual("New", cart.Cart.Lines[0].Dish.Name);
            Assert.AreEqual(12m, cart.Cart.Total);
        }

        [Test]
        public void ProjectData_CatalogHasTheGenericDish()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<DishModelCatalog>("Assets/Data/DishModelCatalog.asset");
            Assert.IsTrue(catalog.TryGetModelPrefab(LocalMenuStore.GenericModelKey, out _));
        }
    }
}
