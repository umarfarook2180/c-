
# Assignment 2 – E-Commerce Cart System (C# / .NET 10)

A modular, console-based shopping cart prototype for **Nova Mart** implementing OOP, input validation, custom exceptions, JSON-backed catalog, and a menu-driven UI. Includes stretch goals: **tax**, **discounts**, **update quantity**, **export summary**, and **persist catalog after checkout**.

## Folder Structure
```
ECommerceCart_net10/
├── ECommerceCart.csproj
├── Program.cs
├── Models/
│   ├── Product.cs
│   └── CartItem.cs
├── Services/
│   └── ShoppingCart.cs
├── Exceptions/
│   └── CustomExceptions.cs
├── Data/
│   └── catalog.json
├── exports/  # generated summaries (.txt, .json)
└── README.md
```

## Prerequisites
- .NET SDK **10.0.x** (you have `10.0.102`)

## Build & Run
```bash
cd ECommerceCart_net10
# restore & build
 dotnet build
# run
 dotnet run
```

## Console Menu
```
1. View Catalog
2. Add Item to Cart
3. Remove Item from Cart
4. Update Quantity (Cart)
5. View Cart
6. Checkout
7. Export Cart/Checkout Summary
0. Exit
```

## Testing Scenarios (How to verify)
- **Valid/Invalid quantity**: Try quantity `0` or `-1` → error; try `2` → success.
- **More than stock**: If stock is 8, try adding 10 → `OutOfStockException` handled with friendly message.
- **Add same product twice**: Add ID 1 with qty 2, then add again qty 3 → cart shows qty 5 (combined).
- **Remove product & view cart**: Add a couple of items, remove one by ID → cart table updates.
- **Checkout & final stock**: Checkout → totals shown, stock reduced and **persisted** to `Data/catalog.json`.

## Sample Output (trimmed)
```
--- PRODUCT CATALOG ---
ID   Product                        Price      Stock
1    Wireless Mouse                 ₹799.99        25
...

--- CART ---
ID   Product                      Qty      Price     Subtotal
1    Wireless Mouse                2     ₹799.99     ₹1,599.98
---------------------------------------------------------------
Subtotal: ₹1,599.98
Tax: ₹287.996 (18%)
Grand Total: ₹1,887.98
```

## Assumptions
- Catalog is static JSON loaded at startup.
- Cart state is in-memory for the process.
- Currency is treated as decimal; simple tax/discount rules for demo.

## Known Limitations
- No concurrency control; single-user console app.
- No authentication or persistent cart per user.
- Not localized; uses system currency formatting.

## Stretch Goals Implemented
- **Tax & Discount** in `ShoppingCart.CalculateTotals()`.
- **Export** summary to `/exports` as `.txt` and `.json`.
- **Update Quantity** via menu option 4.
- **Persist** catalog stock back to `Data/catalog.json` after checkout.

## Notes
- You can tweak `TaxRatePercent`, `DiscountThreshold`, and `DiscountPercent` in `Program.cs`.
- Add/edit products directly in `Data/catalog.json`.
```
[
  { "Id": 1, "Name": "Wireless Mouse", "Price": 799.99, "Stock": 25 },
  ...
]
```

