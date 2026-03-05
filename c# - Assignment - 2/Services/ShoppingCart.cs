
using System.Text;
using ECommerceCart.Exceptions;
using ECommerceCart.Models;

namespace ECommerceCart.Services;

public class ShoppingCart
{
    private readonly Dictionary<int, CartItem> _items = new();

    // Tax and discount (stretch goal)
    public decimal TaxRatePercent { get; set; } = 0m; // e.g., 18m => 18%
    public decimal DiscountThreshold { get; set; } = 5000m; // apply discount if subtotal > threshold
    public decimal DiscountPercent { get; set; } = 5m; // 5%

    public IReadOnlyCollection<CartItem> Items => _items.Values;

    public void AddItem(Product product, int quantity)
    {
        if (quantity <= 0)
            throw new InvalidQuantityException("Quantity must be greater than zero.");

        if (product.Stock < quantity + GetExistingQuantity(product.Id))
            throw new OutOfStockException($"Only {product.Stock - GetExistingQuantity(product.Id)} unit(s) of '{product.Name}' left in stock.");

        if (_items.TryGetValue(product.Id, out var existing))
        {
            existing.SetQuantity(existing.Quantity + quantity);
        }
        else
        {
            _items[product.Id] = new CartItem(product, quantity);
        }
    }

    public void AddItem(int productId, int quantity, IDictionary<int, Product> catalog)
    {
        if (!catalog.TryGetValue(productId, out var product))
            throw new ProductNotFoundException($"Product with ID {productId} not found.");
        AddItem(product, quantity);
    }

    public void UpdateQuantity(int productId, int newQuantity)
    {
        if (newQuantity <= 0)
            throw new InvalidQuantityException("Quantity must be greater than zero.");
        if (!_items.TryGetValue(productId, out var item))
            throw new ProductNotFoundException($"Product with ID {productId} not in cart.");
        var product = item.Product;
        // Check against product stock
        if (newQuantity > product.Stock)
            throw new OutOfStockException($"Cannot set quantity to {newQuantity}. Only {product.Stock} in stock.");
        item.SetQuantity(newQuantity);
    }

    public void RemoveItem(int productId)
    {
        if (!_items.Remove(productId))
            throw new ProductNotFoundException($"Product with ID {productId} not in cart.");
    }

    public (decimal Subtotal, decimal Discount, decimal Tax, decimal GrandTotal) CalculateTotals()
    {
        var subtotal = _items.Values.Sum(i => i.Subtotal);
        var discount = subtotal > DiscountThreshold ? Math.Round(subtotal * (DiscountPercent / 100m), 2) : 0m;
        var taxable = subtotal - discount;
        var tax = Math.Round(taxable * (TaxRatePercent / 100m), 2);
        var grand = taxable + tax;
        return (subtotal, discount, tax, grand);
    }

    public string GetCartTable()
    {
        if (_items.Count == 0) return "(Cart is empty)";
        var sb = new StringBuilder();
        sb.AppendLine($"{"ID",-4} {"Product",-28} {"Qty",5} {"Price",10} {"Subtotal",12}");
        foreach (var ci in _items.Values)
        {
            sb.AppendLine($"{ci.Product.Id,-4} {ci.Product.Name,-28} {ci.Quantity,5} {ci.Product.Price,10:C} {ci.Subtotal,12:C}");
        }
        var (subtotal, discount, tax, grand) = CalculateTotals();
        sb.AppendLine(new string('-', 64));
        sb.AppendLine($"Subtotal: {subtotal:C}");
        if (discount > 0) sb.AppendLine($"Discount: -{discount:C} ({DiscountPercent}% over {DiscountThreshold:C})");
        if (TaxRatePercent > 0) sb.AppendLine($"Tax: {tax:C} ({TaxRatePercent}% )");
        sb.AppendLine($"Grand Total: {grand:C}");
        return sb.ToString();
    }

    public int GetExistingQuantity(int productId)
        => _items.TryGetValue(productId, out var existing) ? existing.Quantity : 0;

    public Dictionary<string, object> BuildSummary()
    {
        var items = _items.Values.Select(ci => new Dictionary<string, object>
        {
            ["id"] = ci.Product.Id,
            ["name"] = ci.Product.Name,
            ["price"] = ci.Product.Price,
            ["quantity"] = ci.Quantity,
            ["subtotal"] = ci.Subtotal,
        }).ToList();
        var (subtotal, discount, tax, grand) = CalculateTotals();
        return new Dictionary<string, object>
        {
            ["items"] = items,
            ["subtotal"] = subtotal,
            ["discount"] = discount,
            ["tax"] = tax,
            ["grandTotal"] = grand,
            ["generatedAt"] = DateTime.Now.ToString("u")
        };
    }

    public void Clear() => _items.Clear();
}
