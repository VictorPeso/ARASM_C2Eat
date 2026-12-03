using System;
using C2Eat.Domain;
using C2Eat.Services;
using NUnit.Framework;

namespace C2Eat.Tests.EditMode
{
    public class CartTests
    {
        private static readonly Dish Salad = new Dish("salad", "Caesar Salad", DishCategory.Starter, 7.50m, "salad");
        private static readonly Dish Paella = new Dish("paella", "Paella", DishCategory.MainCourse, 12.90m, "paella");

        [Test]
        public void NewCart_IsEmpty()
        {
            var cart = new Cart();

            Assert.IsTrue(cart.IsEmpty);
            Assert.AreEqual(0, cart.ItemCount);
            Assert.AreEqual(0m, cart.Total);
        }

        [Test]
        public void AddingSameDishTwice_IncreasesQuantity()
        {
            var cart = new Cart();

            cart.Add(Paella);
            cart.Add(Paella);

            Assert.AreEqual(1, cart.Lines.Count);
            Assert.AreEqual(2, cart.Lines[0].Quantity);
            Assert.AreEqual(25.80m, cart.Lines[0].Subtotal);
        }

        [Test]
        public void Totals_AddUpAllLines()
        {
            var cart = new Cart();

            cart.Add(Paella);
            cart.Add(Salad);
            cart.Add(Paella);

            Assert.AreEqual(3, cart.ItemCount);
            Assert.AreEqual(33.30m, cart.Total);
            Assert.AreEqual("paella", cart.Lines[0].Dish.Id, "Lines keep the order in which dishes were first added.");
        }

        [Test]
        public void Add_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new Cart().Add(null));
        }

        [Test]
        public void Service_NotifiesOnAddAndClear()
        {
            var service = new CartService();
            int notifications = 0;
            service.Changed += () => notifications++;

            service.Add(Salad);
            service.Clear();
            service.Clear(); // already empty: no notification

            Assert.AreEqual(2, notifications);
            Assert.IsTrue(service.Cart.IsEmpty);
        }
    }
}
