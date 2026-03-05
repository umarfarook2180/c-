
using ECommerceCart.Models;

namespace ECommerceCart.Models;

public class CartItem
{
    public Product Product { get; }
    public int Quantity { get; private set; }

    public CartItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public void SetQuantity(int quantity)
    {
        Quantity = quantity;
    }

    public decimal Subtotal => Product.Price * Quantity;
}
