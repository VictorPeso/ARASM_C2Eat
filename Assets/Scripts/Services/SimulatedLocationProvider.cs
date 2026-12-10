using System;
using C2Eat.Domain;

namespace C2Eat.Services
{
    /// <summary>
    /// A fixed position set by the app, used where there is no GPS (Unity Editor, desktop).
    /// </summary>
    public sealed class SimulatedLocationProvider : ILocationProvider
    {
        public bool HasLocation => true;
        public GeoCoordinate CurrentLocation { get; private set; }

        public event Action<GeoCoordinate> LocationChanged;

        public SimulatedLocationProvider(GeoCoordinate location)
        {
            CurrentLocation = location;
        }

        public void SetLocation(GeoCoordinate location)
        {
            if (location.Equals(CurrentLocation))
                return;
            CurrentLocation = location;
            LocationChanged?.Invoke(location);
        }
    }
}
