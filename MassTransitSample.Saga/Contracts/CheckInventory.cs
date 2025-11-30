namespace MassTransitSample.Saga.Contracts;

public class CheckInventory
{
    public Guid OrderId { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class InventoryChecked
{
    public Guid OrderId { get; set; }
    public bool Available { get; set; }
    public int CurrentStock { get; set; }
    public string Message { get; set; } = string.Empty;
}


