using System;

namespace C2Eat.Domain
{
    /// <summary>
    /// A dish on a restaurant's menu. <see cref="ModelKey"/> identifies its 3D model
    /// without referencing any engine asset.
    /// </summary>
    public sealed class Dish
    {
        public string Id { get; }
        public string Name { get; }
        public DishCategory Category { get; }
        public decimal Price { get; }
        public string ModelKey { get; }

        public Dish(string id, string name, DishCategory category, decimal price, string modelKey)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Dish id is required.", nameof(id));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException($"Dish '{id}': name is required.", nameof(name));
            if (price < 0)
                throw new ArgumentOutOfRangeException(nameof(price), $"Dish '{id}': price cannot be negative.");
            if (string.IsNullOrWhiteSpace(modelKey))
                throw new ArgumentException($"Dish '{id}': model key is required.", nameof(modelKey));

            Id = id;
            Name = name;
            Category = category;
            Price = price;
            ModelKey = modelKey;
        }

        public override string ToString() => $"{Name} ({Id})";
    }
}
