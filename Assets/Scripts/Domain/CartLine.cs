namespace C2Eat.Domain
{
    /// <summary>
    /// One dish in the cart with its quantity.
    /// </summary>
    public sealed class CartLine
    {
        public Dish Dish { get; internal set; }
        public int Quantity { get; private set; }
        public decimal Subtotal => Dish.Price * Quantity;

        internal CartLine(Dish dish)
        {
            Dish = dish;
            Quantity = 1;
        }

        internal void Increment() => Quantity++;
    }
}
