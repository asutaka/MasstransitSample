namespace MassTransitSample.Worker.Services;

public class OrderServiceClient
{
    private readonly string _serviceUrl;

    public OrderServiceClient(string serviceUrl = "http://localhost:5001")
    {
        _serviceUrl = serviceUrl;
    }

    public async Task<(string OrderId, string OrderNumber, decimal Amount, string Status)?> GetOrderAsync(Guid orderId)
    {
        // Mock implementation - sẽ thay bằng gRPC call thật
        // Thực tế sẽ gọi Order Service qua gRPC để lấy thông tin
        await Task.Delay(50);
        
        // Mock: trả về thông tin đơn hàng giả
        return (orderId.ToString(), $"SO-{orderId}", 100000, "Submitted");
    }
}

