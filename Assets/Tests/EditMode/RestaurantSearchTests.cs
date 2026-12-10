using System.Linq;
using C2Eat.Domain;
using C2Eat.Services;
using NUnit.Framework;

namespace C2Eat.Tests.EditMode
{
    public class RestaurantSearchTests
    {
        private static readonly GeoCoordinate Somewhere = new GeoCoordinate(41.27, 1.98);

        private static readonly Restaurant[] Restaurants =
        {
            new Restaurant("canal", "El Racó del Canal", "Catalan", Somewhere, false),
            new Restaurant("trattoria", "Trattoria Bella Vista", "Italian", Somewhere, false),
            new Restaurant("eetac", "EETAC dining hall", "University cafeteria", Somewhere, true),
            new Restaurant("pizza", "Pizzeria Roma", "Italian", Somewhere, false),
        };

        private static string[] Ids(string query) => RestaurantSearch.Find(Restaurants, query).Select(r => r.Id).ToArray();

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void EmptyQuery_FindsNothing(string query)
        {
            Assert.IsEmpty(Ids(query));
        }

        [Test]
        public void IgnoresCaseAndAccents()
        {
            Assert.AreEqual(new[] { "canal" }, Ids("RACO"));
            Assert.AreEqual(new[] { "canal" }, Ids("racó"));
        }

        [Test]
        public void MatchesCuisine()
        {
            Assert.AreEqual(new[] { "trattoria", "pizza" }, Ids("italian"));
        }

        [Test]
        public void NameStartingWithQueryComesFirst()
        {
            // "El Racó..." and "EETAC..." start with "e"; the other two only contain it.
            Assert.AreEqual(new[] { "canal", "eetac", "trattoria", "pizza" }, Ids("e"));
        }

        [Test]
        public void NoMatch_FindsNothing()
        {
            Assert.IsEmpty(Ids("sushi"));
        }
    }
}
