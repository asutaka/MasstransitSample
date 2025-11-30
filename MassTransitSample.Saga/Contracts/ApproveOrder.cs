using System;

namespace MassTransitSample.Saga.Contracts
{
    public class ApproveOrder
    {
        public Guid OrderId { get; set; }
        public string ApprovedBy { get; set; } = string.Empty;
    }
}

