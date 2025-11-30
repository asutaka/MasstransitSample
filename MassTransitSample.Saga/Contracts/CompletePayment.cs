using System;

namespace MassTransitSample.Saga.Contracts
{
    public class CompletePayment
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
    }
}

