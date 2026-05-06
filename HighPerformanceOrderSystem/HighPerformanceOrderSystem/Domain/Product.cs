namespace HighPerformanceOrderSystem.Domain;

public record Product(Guid Id, string Name, decimal Price);
public record InventoryRecord(Guid ProductId, int Available);
