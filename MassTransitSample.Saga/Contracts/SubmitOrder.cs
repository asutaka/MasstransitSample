using System;

namespace MassTransitSample.Saga.Contracts
{
    public class SubmitOrder
    {
        public Guid OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}

