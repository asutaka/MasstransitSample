namespace MassTransitSample.Worker.Services;

public class PaymentServiceClient
{
    private readonly string _serviceUrl;

    public PaymentServiceClient(string serviceUrl = "http://localhost:5003")
    {
        _serviceUrl = serviceUrl;
    }

    public async Task<(bool IsValid, string PaymentId, string Message)> ValidatePaymentAsync(Guid orderId, string paymentMethod, decimal amount)
    {
        // Mock implementation - sẽ thay bằng gRPC call thật
        await Task.Delay(100); // Simulate network delay
        
        // Mock: luôn validate thành công nếu amount > 0
        var isValid = amount > 0;
        return (isValid, Guid.NewGuid().ToString(), isValid ? "Payment validated" : "Invalid payment");
    }
}

