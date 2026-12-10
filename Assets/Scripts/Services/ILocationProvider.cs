using System;
using C2Eat.Domain;

namespace C2Eat.Services
{
    /// <summary>
    /// The user's current position. Today it is simulated; a device GPS provider can replace it
    /// without changes to the UI.
    /// </summary>
    public interface ILocationProvider
    {
        bool HasLocation { get; }

        /// <summary>Only meaningful when <see cref="HasLocation"/> is true.</summary>
        GeoCoordinate CurrentLocation { get; }

        event Action<GeoCoordinate> LocationChanged;
    }
}
