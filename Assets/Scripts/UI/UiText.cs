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
        public const string Back = "Back";
        public const string AddToCart = "Add to cart";
        public const string YourOrder = "Your order";
        public const string EmptyCart = "Your cart is empty";
        public const string Total = "Total";
        public const string Close = "Close";

        public static string FormatPrice(decimal price) =>
            "€" + price.ToString("0.00", CultureInfo.InvariantCulture);

        public static string CartButton(int itemCount) => $"Cart ({itemCount})";

        public static string DishAdded(string dishName) => $"{dishName} added";
    }
}
