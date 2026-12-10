using C2Eat.Domain;
using C2Eat.UI;
using NUnit.Framework;

namespace C2Eat.Tests.EditMode
{
    public class DistanceTests
    {
        [Test]
        public void SamePoint_IsZero()
        {
            var point = new GeoCoordinate(41.2755, 1.9870);
            Assert.AreEqual(0, GeoDistance.Meters(point, point), 1e-6);
        }

        [Test]
        public void BarcelonaToMadrid_IsAbout505Kilometres()
        {
            double meters = GeoDistance.Meters(new GeoCoordinate(41.3851, 2.1734), new GeoCoordinate(40.4168, -3.7038));
            Assert.AreEqual(505_000, meters, 2_000);
        }

        [Test]
        public void IsSymmetric()
        {
            var a = new GeoCoordinate(41.2791, 1.9789);
            var b = new GeoCoordinate(41.2755, 1.9870);
            Assert.AreEqual(GeoDistance.Meters(a, b), GeoDistance.Meters(b, a), 1e-6);
        }

        [TestCase(0, "0 m")]
        [TestCase(786.4, "790 m")]
        [TestCase(994, "990 m")]
        [TestCase(995, "1.0 km")]
        [TestCase(1234, "1.2 km")]
        public void FormatDistance(double meters, string expected)
        {
            Assert.AreEqual(expected, UiText.FormatDistance(meters));
        }
    }
}
