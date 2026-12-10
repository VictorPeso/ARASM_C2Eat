using System;

namespace C2Eat.Domain
{
    /// <summary>
    /// A restaurant shown on the map. Only restaurants with a menu can be entered.
    /// </summary>
    public sealed class Restaurant
    {
        public string Id { get; }
        public string Name { get; }
        public string Cuisine { get; }
        public GeoCoordinate Location { get; }
        public bool HasMenu { get; }

        public Restaurant(string id, string name, string cuisine, GeoCoordinate location, bool hasMenu)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Restaurant id is required.", nameof(id));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Restaurant name is required.", nameof(name));
            if (string.IsNullOrWhiteSpace(cuisine))
                throw new ArgumentException("Restaurant cuisine is required.", nameof(cuisine));

            Id = id;
            Name = name;
            Cuisine = cuisine;
            Location = location;
            HasMenu = hasMenu;
        }

        public override string ToString() => $"{Name} ({Id})";
    }
}
