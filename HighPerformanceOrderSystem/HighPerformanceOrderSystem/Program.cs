using HighPerformanceOrderSystem.Data;
using HighPerformanceOrderSystem.Domain;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Order System ===\n");

        // --- Regular Order ---
        var regular = new RegularOrder { CustomerName = "John" };
        regular.AddItem(new Product(Guid.NewGuid(), "Mouse", 29.99m), 2);
        regular.AddItem(new Product(Guid.NewGuid(), "Keyboard", 89.99m), 1);
        regular.Checkout();
        Console.WriteLine(regular.Summary());

        // --- Express Order ---
        Console.WriteLine();
        var express = new ExpressOrder { CustomerName = "Jane" };
        express.AddItem(new Product(Guid.NewGuid(), "USB Hub", 45m), 1);
        express.Checkout();
        Console.WriteLine(express.Summary());

        // --- Bulk Order ---
        Console.WriteLine();
        var bulk = new BulkOrder { CustomerName = "Acme Corp" };
        bulk.AddItem(new Product(Guid.NewGuid(), "Chair", 199.99m), 20);
        bulk.Checkout();
        Console.WriteLine(bulk.Summary());

        // --- Remove Item ---
        Console.WriteLine("\n--- Removing item ---");
        var order = new RegularOrder { CustomerName = "Test" };
        var p1 = new Product(Guid.NewGuid(), "A", 50m);
        var p2 = new Product(Guid.NewGuid(), "B", 30m);
        order.AddItem(p1, 1);
        order.AddItem(p2, 1);
        Console.WriteLine($"Before: {order.Items.Count} items");
        order.RemoveItem(p1.Id);
        Console.WriteLine($"After: {order.Items.Count} items");

        // --- Validation Demo ---
        Console.WriteLine("\n--- Validation ---");
        try { new RegularOrder().Checkout(); }
        catch (Exception ex) { Console.WriteLine($"Empty: {ex.Message}"); }
        try { new OrderItem(Guid.NewGuid(), "X", 10m, -1); }
        catch (Exception ex) { Console.WriteLine($"Neg qty: {ex.Message}"); }

        // --- IDbExecutor Demo ---
        Console.WriteLine("\n--- DbExecutor Ready ---");
        Console.WriteLine("IDbExecutor supports: ExecuteAsync (insert/update/delete), QueryOneAsync (SELECT)");

        Console.WriteLine("\nDone.");
    }
}
