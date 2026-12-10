using System;

namespace C2Eat.Domain
{
    /// <summary>
    /// Straight-line distance over the Earth's surface (haversine formula, spherical Earth).
    /// Accurate to well under 1% at city scale, which is enough to show "800 m away".
    /// </summary>
    public static class GeoDistance
    {
        /// <summary>Mean Earth radius (IUGG).</summary>
        private const double EarthRadiusMeters = 6371008.8;

        public static double Meters(GeoCoordinate from, GeoCoordinate to)
        {
            double latitude1 = ToRadians(from.Latitude);
            double latitude2 = ToRadians(to.Latitude);
            double deltaLatitude = latitude2 - latitude1;
            double deltaLongitude = ToRadians(to.Longitude - from.Longitude);

            double a = Math.Sin(deltaLatitude / 2) * Math.Sin(deltaLatitude / 2)
                       + Math.Cos(latitude1) * Math.Cos(latitude2) * Math.Sin(deltaLongitude / 2) * Math.Sin(deltaLongitude / 2);
            return 2 * EarthRadiusMeters * Math.Asin(Math.Min(1, Math.Sqrt(a)));
        }

        private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
    }
}
