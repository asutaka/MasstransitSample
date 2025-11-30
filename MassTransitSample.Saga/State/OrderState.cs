using System;
using MassTransit;
using Automatonymous;

namespace MassTransitSample.Saga.State
{
    public class OrderState : SagaStateMachineInstance
    {
        public Guid CorrelationId { get; set; }
        public string CurrentState { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? NotifiedAt { get; set; }
        public string CancelReason { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
        public string PaymentReference { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public bool InventoryChecked { get; set; }
        public bool PaymentValidated { get; set; }
        public string PaymentId { get; set; } = string.Empty;
        public DateTime? EmailSentAt { get; set; }
    }
}

