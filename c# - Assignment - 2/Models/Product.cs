
namespace ECommerceCart.Models;

public class Product
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public int Stock { get; set; }

    public override string ToString()
        => $"#{Id,-3} {Name,-30} | Price: {Price,8:C} | Stock: {Stock,3}";
}
