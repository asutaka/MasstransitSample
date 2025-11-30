using System;

namespace MassTransitSample.Saga.Contracts
{
    public class NotifyCustomer
    {
        public Guid OrderId { get; set; }
        public string Channel { get; set; } = "email";
        public string Message { get; set; } = string.Empty;
    }
}

