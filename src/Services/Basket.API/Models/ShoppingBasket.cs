namespace Basket.API.Models;

public class ShoppingBasket
{
    public string UserId { get; set; } = string.Empty;
    public List<BasketItem> Items { get; set; } = new();
    
    public decimal Total => Items.Sum(item => item.UnitPrice * item.Quantity);
}

