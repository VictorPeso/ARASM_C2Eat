using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using C2Eat.Domain;

namespace C2Eat.Services
{
    /// <summary>
    /// Finds restaurants by name or cuisine, ignoring case and accents ("raco" finds "Racó").
    /// Restaurants whose name starts with the query come first; otherwise the original order is kept.
    /// </summary>
    public static class RestaurantSearch
    {
        public static IReadOnlyList<Restaurant> Find(IReadOnlyList<Restaurant> restaurants, string query)
        {
            if (restaurants == null)
                throw new ArgumentNullException(nameof(restaurants));

            string normalizedQuery = Normalize(query);
            var nameStartsWith = new List<Restaurant>();
            var otherMatches = new List<Restaurant>();
            if (normalizedQuery.Length == 0)
                return nameStartsWith;

            foreach (Restaurant restaurant in restaurants)
            {
                string name = Normalize(restaurant.Name);
                if (name.StartsWith(normalizedQuery, StringComparison.Ordinal))
                    nameStartsWith.Add(restaurant);
                else if (name.Contains(normalizedQuery) || Normalize(restaurant.Cuisine).Contains(normalizedQuery))
                    otherMatches.Add(restaurant);
            }

            nameStartsWith.AddRange(otherMatches);
            return nameStartsWith;
        }

        /// <summary>Lower case without accents or surrounding spaces.</summary>
        private static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            string decomposed = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(decomposed.Length);
            foreach (char character in decomposed)
                if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                    builder.Append(character);
            return builder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
