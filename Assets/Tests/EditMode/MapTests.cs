using System;
using C2Eat.Domain;
using NUnit.Framework;

namespace C2Eat.Tests.EditMode
{
    public class MapTests
    {
        [TestCase(91, 0)]
        [TestCase(-91, 0)]
        [TestCase(0, 181)]
        [TestCase(double.NaN, 0)]
        public void GeoCoordinate_OutOfRange_Throws(double latitude, double longitude)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new GeoCoordinate(latitude, longitude));
        }

        [Test]
        public void WebMercator_OriginIsCenterOfTheWorld()
        {
            (double x, double y) = WebMercator.ToNormalized(new GeoCoordinate(0, 0));

            Assert.AreEqual(0.5, x, 1e-12);
            Assert.AreEqual(0.5, y, 1e-12);
        }

        [Test]
        public void WebMercator_NorthIsUpAndEastIsRight()
        {
            (double x, double y) = WebMercator.ToNormalized(new GeoCoordinate(WebMercator.MaxLatitude, 180));

            Assert.AreEqual(1.0, x, 1e-12);
            Assert.AreEqual(0.0, y, 1e-6);
        }

        [Test]
        public void WebMercator_RoundTripKeepsPosition()
        {
            var eetac = new GeoCoordinate(41.2755, 1.9870);

            (double x, double y) = WebMercator.ToNormalized(eetac);
            GeoCoordinate back = WebMercator.FromNormalized(x, y);

            Assert.AreEqual(eetac.Latitude, back.Latitude, 1e-9);
            Assert.AreEqual(eetac.Longitude, back.Longitude, 1e-9);
        }

        [Test]
        public void WebMercator_MatchesOpenStreetMapTileNumbers()
        {
            // Expected values from the formula on the OpenStreetMap wiki ("Slippy map tilenames"): y = (1 - asinh(tan(lat)) / pi) / 2 * 2^z.
            (double x, double y) = WebMercator.ToNormalized(new GeoCoordinate(41.2755, 1.9870));
            const int tilesPerSide = 1 << 15;

            Assert.AreEqual(16564, (int)Math.Floor(x * tilesPerSide));
            Assert.AreEqual(12252, (int)Math.Floor(y * tilesPerSide));
        }
    }
}
