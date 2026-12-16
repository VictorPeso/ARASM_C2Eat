using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace C2Eat.Domain
{
    /// <summary>Why the text entered for a dish was rejected.</summary>
    public enum DishDetailsError
    {
        None,
        NameMissing,
        NameTooLong,
        PriceInvalid,
        DescriptionTooLong
    }

    /// <summary>
    /// What the restaurant can write about a dish. Created only from valid input.
    /// </summary>
    public sealed class DishDetails
    {
        public const int MaxNameLength = 40;
        public const int MaxDescriptionLength = 200;

        // Up to 999.99, with a decimal point or comma. Thousands separators are not accepted: "1.234" would be ambiguous.
        private static readonly Regex PriceFormat = new Regex(@"^[0-9]{1,3}([.,][0-9]{1,2})?$");

        public string Name { get; }
        public DishCategory Category { get; }
        public decimal Price { get; }
        public string Description { get; }
        public IReadOnlyList<Allergen> Allergens { get; }

        private DishDetails(string name, DishCategory category, decimal price, string description, IReadOnlyList<Allergen> allergens)
        {
            Name = name;
            Category = category;
            Price = price;
            Description = description;
            Allergens = allergens;
        }

        /// <param name="details">The validated details, or null if there is an error.</param>
        public static DishDetailsError TryCreate(string name, DishCategory category, string price, string description,
            IEnumerable<Allergen> allergens, out DishDetails details)
        {
            details = null;
            name = name?.Trim() ?? string.Empty;
            description = description?.Trim() ?? string.Empty;

            if (name.Length == 0)
                return DishDetailsError.NameMissing;
            if (name.Length > MaxNameLength)
                return DishDetailsError.NameTooLong;
            if (!TryParsePrice(price, out decimal parsedPrice))
                return DishDetailsError.PriceInvalid;
            if (description.Length > MaxDescriptionLength)
                return DishDetailsError.DescriptionTooLong;

            details = new DishDetails(name, category, parsedPrice, description,
                (allergens ?? Enumerable.Empty<Allergen>()).ToArray());
            return DishDetailsError.None;
        }

        private static bool TryParsePrice(string text, out decimal price)
        {
            price = 0;
            text = text?.Replace("€", string.Empty).Trim() ?? string.Empty;
            return PriceFormat.IsMatch(text)
                && decimal.TryParse(text.Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out price);
        }
    }
}
