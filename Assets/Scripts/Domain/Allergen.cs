namespace C2Eat.Domain
{
    /// <summary>
    /// The 14 allergens that must be declared in the EU (Regulation 1169/2011, Annex II).
    /// Values are stored in assets and saved menus: never renumber them.
    /// </summary>
    public enum Allergen
    {
        Gluten = 0,
        Crustaceans = 1,
        Eggs = 2,
        Fish = 3,
        Peanuts = 4,
        Soybeans = 5,
        Milk = 6,
        Nuts = 7,
        Celery = 8,
        Mustard = 9,
        Sesame = 10,
        Sulphites = 11,
        Lupin = 12,
        Molluscs = 13
    }
}
