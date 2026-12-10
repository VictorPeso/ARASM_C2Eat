using System.Globalization;

namespace C2Eat.UI
{
    /// <summary>
    /// Fixed interface strings and formats, kept in one place so a second language can be added later.
    /// </summary>
    public static class UiText
    {
        public const string AppTitle = "C2Eat";
        public const string AppSubtitle = "See to Eat";
        public const string MapAttribution = "© OpenStreetMap contributors";
        public const string SearchRestaurants = "Search restaurants";
        public const string NoRestaurantsFound = "No restaurants found";
        public const string Enter = "Enter";
        public const string ComingSoon = "Coming soon";
        public const string Back = "Back";
        public const string AddToCart = "Add to cart";
        public const string YourOrder = "Your order";
        public const string EmptyCart = "Your cart is empty";
        public const string Total = "Total";
        public const string Close = "Close";

        public static string FormatPrice(decimal price) =>
            "€" + price.ToString("0.00", CultureInfo.InvariantCulture);

        public static string CartButton(int itemCount) => $"Cart ({itemCount})";

        public static string SearchResult(string name, string cuisine) =>
            $"<b>{name}</b>\n<size=75%><color=#B8B8C0>{cuisine}</color></size>";

        public static string DishAdded(string dishName) => $"{dishName} added";
    }
}
