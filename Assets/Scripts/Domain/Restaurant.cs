using System;

namespace C2Eat.Domain
{
    /// <summary>
    /// A restaurant whose menu can be browsed in C2Eat.
    /// </summary>
    public sealed class Restaurant
    {
        public string Id { get; }
        public string Name { get; }

        public Restaurant(string id, string name)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Restaurant id is required.", nameof(id));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Restaurant name is required.", nameof(name));

            Id = id;
            Name = name;
        }

        public override string ToString() => $"{Name} ({Id})";
    }
}
