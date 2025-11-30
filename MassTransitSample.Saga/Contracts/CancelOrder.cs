using System;

namespace MassTransitSample.Saga.Contracts
{
    public class CancelOrder
    {
        public Guid OrderId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}

