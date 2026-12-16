using System;
using System.Globalization;
using C2Eat.Domain;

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
        public const string Info = "Info";
        public const string Allergens = "Allergens";
        public const string NoAllergensDeclared = "No allergens declared";
        public const string YourOrder = "Your order";
        public const string EmptyCart = "Your cart is empty";
        public const string Total = "Total";
        public const string Close = "Close";
        public const string Customer = "Customer";
        public const string Owner = "Owner";
        public const string UploadModel = "Upload model";
        public const string RestorePlaceholder = "Restore placeholder";
        public const string Scale = "Scale";
        public const string Reset = "Reset";
        public const string SelectDishFirst = "Select a dish to manage it, or add a new one";
        public const string AddDish = "Add dish";
        public const string EditDish = "Edit dish";
        public const string DeleteDish = "Delete dish";
        public const string Delete = "Delete";
        public const string DeleteDishMessage = "It will be removed from the menu, together with its uploaded 3D model.";
        public const string RestoreOriginalMenu = "Restore original menu";
        public const string Restore = "Restore";
        public const string RestoreOriginalMenuMessage = "The original dishes will return as they were, without your edits. Dishes you added are kept.";
        public const string DishName = "Name";
        public const string Category = "Category";
        public const string PriceInEuros = "Price (€)";
        public const string AllergensToMark = "Allergens (tap to mark)";
        public const string Cancel = "Cancel";
        public const string Save = "Save";
        public const string DishSaved = "Dish saved";
        public const string CouldNotSave = "The dish could not be saved";
        public const string DishDeleted = "Dish deleted";
        public const string OriginalMenuRestored = "Original menu restored";
        public const string CouldNotChangeMenu = "The menu could not be changed";
        public const string ChooseGlbFile = "Choose a GLB model";
        public const string LoadingModel = "Loading model...";
        public const string StartingCamera = "Starting camera...";
        public const string PointAtMarker = "Point the camera at the menu marker";
        public const string ModelUploaded = "Model uploaded";
        public const string PlaceholderRestored = "Placeholder restored";
        public const string InvalidGlbFile = "Not a valid GLB file";

        public static string FormatPrice(decimal price) =>
            "€" + price.ToString("0.00", CultureInfo.InvariantCulture);

        public static string CartButton(int itemCount) => $"Cart ({itemCount})";

        public static string SearchResult(string name, string cuisine) =>
            $"<b>{name}</b>\n<size=75%><color=#B8B8C0>{cuisine}</color></size>";

        /// <summary>"790 m" below one kilometre (rounded to 10 m), otherwise "1.2 km".</summary>
        public static string FormatDistance(double meters)
        {
            if (meters < 995)
                return (Math.Round(meters / 10) * 10).ToString("0", CultureInfo.InvariantCulture) + " m";
            return (meters / 1000).ToString("0.0", CultureInfo.InvariantCulture) + " km";
        }

        public static string CuisineWithDistance(string cuisine, double meters) => $"{cuisine} · {FormatDistance(meters)}";

        public static string Percent(int value) => value.ToString(CultureInfo.InvariantCulture) + " %";

        public static string OwnerStatus(string dishName, bool hasUploadedModel, bool uploadAvailable)
        {
            string model = hasUploadedModel ? "Scanned model" : "Placeholder model";
            string status = $"<b>{dishName}</b> · {model}";
            return uploadAvailable ? status : status + "\n<size=80%>Upload not available on this device</size>";
        }

        public static string AllergenName(Allergen allergen) => allergen.ToString();

        public static string CategoryName(DishCategory category) =>
            category == DishCategory.MainCourse ? "Main course" : category.ToString();

        public static string DescriptionWithCount(int length, int maximum) => $"Description ({length}/{maximum})";

        public static string DishError(DishDetailsError error)
        {
            switch (error)
            {
                case DishDetailsError.NameMissing: return "Enter a name";
                case DishDetailsError.NameTooLong: return $"The name can have up to {DishDetails.MaxNameLength} characters";
                case DishDetailsError.PriceInvalid: return "Enter a price between 0 and 999.99, e.g. 7.50";
                case DishDetailsError.DescriptionTooLong: return $"The description can have up to {DishDetails.MaxDescriptionLength} characters";
                default: return string.Empty;
            }
        }

        public static string DeleteDishQuestion(string dishName) => $"Delete {dishName}?";

        public static string DishAdded(string dishName) => $"{dishName} added";
    }
}
