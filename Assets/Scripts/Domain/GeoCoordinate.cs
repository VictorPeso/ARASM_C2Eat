using System;
using System.Globalization;

namespace C2Eat.Domain
{
    /// <summary>
    /// A WGS84 position in decimal degrees (the system used by GPS and OpenStreetMap).
    /// </summary>
    public readonly struct GeoCoordinate : IEquatable<GeoCoordinate>
    {
        public double Latitude { get; }
        public double Longitude { get; }

        public GeoCoordinate(double latitude, double longitude)
        {
            if (double.IsNaN(latitude) || latitude < -90 || latitude > 90)
                throw new ArgumentOutOfRangeException(nameof(latitude), latitude, "Latitude must be between -90 and 90.");
            if (double.IsNaN(longitude) || longitude < -180 || longitude > 180)
                throw new ArgumentOutOfRangeException(nameof(longitude), longitude, "Longitude must be between -180 and 180.");

            Latitude = latitude;
            Longitude = longitude;
        }

        public bool Equals(GeoCoordinate other) => Latitude.Equals(other.Latitude) && Longitude.Equals(other.Longitude);
        public override bool Equals(object obj) => obj is GeoCoordinate other && Equals(other);
        public override int GetHashCode() => (Latitude.GetHashCode() * 397) ^ Longitude.GetHashCode();

        public override string ToString() =>
            string.Format(CultureInfo.InvariantCulture, "{0:0.00000}, {1:0.00000}", Latitude, Longitude);
    }
}
