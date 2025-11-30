namespace MassTransitSample.Saga.Contracts;

public class ValidatePayment
{
    public Guid OrderId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class PaymentValidated
{
    public Guid OrderId { get; set; }
    public bool IsValid { get; set; }
    public string PaymentId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}


