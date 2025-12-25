public class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    // Helper to get total for this line
    public decimal SubTotal
    {
        get { return Price * Quantity; }
    }
}