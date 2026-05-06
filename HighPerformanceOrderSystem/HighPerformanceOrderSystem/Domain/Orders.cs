namespace HighPerformanceOrderSystem.Domain;

public enum OrderStatus { Draft, Confirmed }

public class OrderItem
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; }
    public decimal UnitPrice { get; init; }
    public int Quantity { get; private set; }
    public decimal LineTotal => UnitPrice * Quantity;

    public OrderItem(Guid id, string name, decimal price, int qty)
    {
        if (qty <= 0) throw new ArgumentException("Quantity must be positive");
        ProductId = id;
        ProductName = name;
        UnitPrice = price;
        Quantity = qty;
    }

    public void ChangeQty(int qty)
    {
        if (qty <= 0) throw new ArgumentException("Quantity must be positive");
        Quantity = qty;
    }
}

public abstract class Order
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string CustomerName { get; init; } = "";
    public OrderStatus Status { get; protected set; } = OrderStatus.Draft;
    private readonly List<OrderItem> _items = new();
    public IReadOnlyList<OrderItem> Items => _items;

    public decimal Subtotal => _items.Sum(i => i.LineTotal);
    public abstract decimal Discount { get; }
    public abstract decimal TaxRate { get; }
    public decimal Total => (Subtotal - Discount) * (1 + TaxRate);
    public abstract string OrderType { get; }

    public void AddItem(Product product, int qty)
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException("Cannot modify confirmed order");
        if (_items.Any(i => i.ProductId == product.Id))
            throw new InvalidOperationException("Already in order");
        _items.Add(new OrderItem(product.Id, product.Name, product.Price, qty));
    }

    public void RemoveItem(Guid productId)
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException("Cannot modify confirmed order");
        var item = _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new InvalidOperationException("Not found");
        _items.Remove(item);
    }

    public void Checkout()
    {
        if (!_items.Any()) throw new InvalidOperationException("Empty order");
        Validate();
        Status = OrderStatus.Confirmed;
    }

    protected abstract void Validate();

    public string Summary()
    {
        var lines = new List<string>
        {
            $"Order: {OrderType} | {CustomerName} | {Status}",
            $"Items: {_items.Count}, Subtotal: ${Subtotal:F2}",
            $"Discount: -${Discount:F2}, Tax: {TaxRate:P0}",
            $"TOTAL: ${Total:F2}"
        };
        return string.Join("\n", lines);
    }
}

public class RegularOrder : Order
{
    public override string OrderType => "Regular";
    public override decimal Discount => 0m;
    public override decimal TaxRate => 0.10m;
    protected override void Validate()
    {
        if (Subtotal < 10) throw new InvalidOperationException("Minimum $10");
    }
}

public class ExpressOrder : Order
{
    public override string OrderType => "Express";
    public override decimal Discount => -15m;
    public override decimal TaxRate => 0.10m;
    protected override void Validate()
    {
        if (Subtotal < 25) throw new InvalidOperationException("Express min $25");
        if (Items.Count > 5) throw new InvalidOperationException("Max 5 items");
    }
}

public class BulkOrder : Order
{
    public override string OrderType => "Bulk";
    public override decimal TaxRate => 0.08m;
    public override decimal Discount => Subtotal switch
    {
        >= 1000 => Subtotal * 0.15m,
        >= 500 => Subtotal * 0.10m,
        _ => 0m
    };
    protected override void Validate()
    {
        if (Items.Sum(i => i.Quantity) < 10)
            throw new InvalidOperationException("Bulk min 10 items");
    }
}
