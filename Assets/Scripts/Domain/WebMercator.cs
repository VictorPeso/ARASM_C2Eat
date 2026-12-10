using System;

namespace C2Eat.Domain
{
    /// <summary>
    /// Web Mercator projection used by OpenStreetMap tiles.
    /// Normalized coordinates cover the whole world as a 0..1 square: x grows to the east, y grows to the south.
    /// At zoom level z the world is 2^z × 2^z tiles, so tile (x, y) = floor(normalized × 2^z).
    /// </summary>
    public static class WebMercator
    {
        /// <summary>Latitude limit of the projection; the map is square between ±this value.</summary>
        public const double MaxLatitude = 85.05112878;

        public static (double X, double Y) ToNormalized(GeoCoordinate coordinate)
        {
            double latitude = Math.Max(-MaxLatitude, Math.Min(MaxLatitude, coordinate.Latitude));
            double sinLatitude = Math.Sin(latitude * Math.PI / 180.0);

            double x = (coordinate.Longitude + 180.0) / 360.0;
            double y = 0.5 - Math.Log((1 + sinLatitude) / (1 - sinLatitude)) / (4 * Math.PI);
            return (x, y);
        }

        public static GeoCoordinate FromNormalized(double x, double y)
        {
            x = Math.Max(0, Math.Min(1, x));
            y = Math.Max(0, Math.Min(1, y));

            double longitude = x * 360.0 - 180.0;
            double latitude = Math.Atan(Math.Sinh(Math.PI * (1 - 2 * y))) * 180.0 / Math.PI;
            return new GeoCoordinate(latitude, longitude);
        }
    }
}
