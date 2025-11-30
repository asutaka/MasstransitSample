using Grpc.Net.Client;

namespace MassTransitSample.Worker.Services;

public class InventoryServiceClient
{
    private readonly string _serviceUrl;

    public InventoryServiceClient(string serviceUrl = "http://localhost:5002")
    {
        _serviceUrl = serviceUrl;
    }

    public async Task<(bool Available, int CurrentStock, string Message)> CheckStockAsync(string productId, int quantity)
    {
        // Mock implementation - sẽ thay bằng gRPC call thật
        await Task.Delay(100); // Simulate network delay
        
        // Mock: luôn có hàng nếu quantity < 100
        var available = quantity < 100;
        return (available, 100, available ? "Stock available" : "Out of stock");
    }
}

