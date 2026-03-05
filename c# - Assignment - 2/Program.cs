using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ECommerceCart.Data;
using ECommerceCart.Exceptions;
using ECommerceCart.Models;
using ECommerceCart.Services;

const string CatalogPath = "Data/catalog.json";

try
{
    // Load catalog
    var catalog = JsonLoader.LoadCatalog(CatalogPath);

    var cart = new ShoppingCart
    {
        TaxRatePercent = 18m,   // change as needed
        DiscountThreshold = 5000m,
        DiscountPercent = 5m
    };

    while (true)
    {
        Console.WriteLine("\n==== Nova Mart - Shopping Cart ====");
        Console.WriteLine("1. View Catalog");
        Console.WriteLine("2. Add Item to Cart");
        Console.WriteLine("3. Remove Item from Cart");
        Console.WriteLine("4. Update Quantity (Cart)");
        Console.WriteLine("5. View Cart");
        Console.WriteLine("6. Checkout");
        Console.WriteLine("7. Export Cart/Checkout Summary");
        Console.WriteLine("0. Exit");
        Console.Write("Select an option: ");
        var input = Console.ReadLine();

        switch (input)
        {
            case "1":
                PrintCatalog(catalog);
                break;
            case "2":
                AddToCart(cart, catalog);
                break;
            case "3":
                RemoveFromCart(cart);
                break;
            case "4":
                UpdateCartQuantity(cart);
                break;
            case "5":
                Console.WriteLine(cart.GetCartTable());
                break;
            case "6":
                Checkout(cart, catalog);
                JsonLoader.SaveCatalog(CatalogPath, catalog); // persist updated stock
                break;
            case "7":
                ExportSummary(cart);
                break;
            case "0":
                Console.WriteLine("Goodbye!");
                return;
            default:
                Console.WriteLine("Invalid selection. Try again.");
                break;
        }
    }
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}

static void PrintCatalog(Dictionary<int, Product> catalog)
{
    Console.WriteLine("\n--- PRODUCT CATALOG ---");
    Console.WriteLine($"{"ID",-4} {"Product",-30} {"Price",10} {"Stock",6}");
    foreach (var p in catalog.Values.OrderBy(p => p.Id))
    {
        Console.WriteLine($"{p.Id,-4} {p.Name,-30} {p.Price,10:C} {p.Stock,6}");
    }
}

static int PromptInt(string message)
{
    while (true)
    {
        Console.Write(message);
        var s = Console.ReadLine();
        if (int.TryParse(s, out var n)) return n;
        Console.WriteLine("Please enter a valid number.");
    }
}

static void AddToCart(ShoppingCart cart, Dictionary<int, Product> catalog)
{
    var productId = PromptInt("Enter Product ID: ");
    var qty = PromptInt("Enter Quantity: ");
    try
    {
        cart.AddItem(productId, qty, catalog);
        Console.WriteLine("Item added/updated in cart.");
        Console.WriteLine(cart.GetCartTable());
    }
    catch (Exception ex) when (ex is InvalidQuantityException || ex is OutOfStockException || ex is ProductNotFoundException)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void RemoveFromCart(ShoppingCart cart)
{
    var productId = PromptInt("Enter Product ID to remove: ");
    try
    {
        cart.RemoveItem(productId);
        Console.WriteLine("Item removed.");
        Console.WriteLine(cart.GetCartTable());
    }
    catch (ProductNotFoundException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void UpdateCartQuantity(ShoppingCart cart)
{
    var productId = PromptInt("Enter Product ID to update: ");
    var qty = PromptInt("Enter new Quantity: ");
    try
    {
        cart.UpdateQuantity(productId, qty);
        Console.WriteLine("Cart updated.");
        Console.WriteLine(cart.GetCartTable());
    }
    catch (Exception ex) when (ex is InvalidQuantityException || ex is OutOfStockException || ex is ProductNotFoundException)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

static void Checkout(ShoppingCart cart, Dictionary<int, Product> catalog)
{
    if (!cart.Items.Any())
    {
        Console.WriteLine("Cart is empty.");
        return;
    }

    Console.WriteLine("\n--- CHECKOUT SUMMARY ---");
    Console.WriteLine(cart.GetCartTable());

    // Deduct stock
    foreach (var item in cart.Items)
    {
        item.Product.Stock -= item.Quantity;
    }

    Console.WriteLine("Updated stock after purchase:");
    Console.WriteLine($"{"ID",-4} {"Product",-30} {"Stock",6}");
    foreach (var item in cart.Items)
    {
        Console.WriteLine($"{item.Product.Id,-4} {item.Product.Name,-30} {item.Product.Stock,6}");
    }

    // Offer export during checkout
    ExportSummary(cart, autoClear: false);

    cart.Clear();
    Console.WriteLine("Checkout complete. Cart cleared.");
}

static void ExportSummary(ShoppingCart cart, bool autoClear = false)
{
    const string ExportsDir = "exports";
    Directory.CreateDirectory(ExportsDir);
    var summary = cart.BuildSummary();
    var ts = DateTime.Now.ToString("yyyyMMdd_HHmmss");
    var jsonPath = Path.Combine(ExportsDir, $"cart_{ts}.json");
    var txtPath = Path.Combine(ExportsDir, $"cart_{ts}.txt");
    File.WriteAllText(jsonPath, JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true }));

    var lines = new List<string>();
    lines.Add("Nova Mart - Cart/Checkout Summary");
    lines.Add(new string('=', 32));
    lines.Add(cart.GetCartTable());
    File.WriteAllLines(txtPath, lines);

    Console.WriteLine($"Summary exported to:\n - {jsonPath}\n - {txtPath}");

    if (autoClear)
    {
        cart.Clear();
        Console.WriteLine("Cart cleared after export.");
    }
}