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
        public const string ChooseRestaurant = "Choose a restaurant";
        public const string Back = "Back";

        public static string FormatPrice(decimal price) =>
            "€" + price.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
