using System;
using Automatonymous;
using MassTransit;
using MassTransitSample.Saga.Contracts;
using MassTransitSample.Services.Contracts;
using OrderStateEntity = MassTransitSample.Saga.State.OrderState;

namespace MassTransitSample.Saga.StateMachines
{
    public class OrderStateMachine : MassTransitStateMachine<OrderStateEntity>
    {
        public MassTransit.State Submitted { get; private set; } = null!;
        public MassTransit.State Approved { get; private set; } = null!;
        public MassTransit.State Paid { get; private set; } = null!;
        public MassTransit.State Cancelled { get; private set; } = null!;
        public MassTransit.State Notified { get; private set; } = null!;

        public MassTransit.Event<SubmitOrder> SubmitOrderEvent { get; private set; } = null!;
        public MassTransit.Event<ApproveOrder> ApproveOrderEvent { get; private set; } = null!;
        public MassTransit.Event<CompletePayment> CompletePaymentEvent { get; private set; } = null!;
        public MassTransit.Event<CancelOrder> CancelOrderEvent { get; private set; } = null!;
        public MassTransit.Event<EmailSentEvent> EmailSentEvent { get; private set; } = null!;

        public OrderStateMachine()
        {
            InstanceState(x => x.CurrentState);

            Event(() => SubmitOrderEvent, x =>
            {
                x.CorrelateById(context => context.Message.OrderId);
                x.InsertOnInitial = true;
            });

            Event(() => ApproveOrderEvent, x =>
            {
                x.CorrelateById(context => context.Message.OrderId);
            });

            Event(() => CompletePaymentEvent, x =>
            {
                x.CorrelateById(context => context.Message.OrderId);
            });

            Event(() => CancelOrderEvent, x =>
            {
                x.CorrelateById(context => context.Message.OrderId);
            });

            Event(() => EmailSentEvent, x =>
            {
                x.CorrelateById(context => context.Message.OrderId);
            });

            Initially(
                When(SubmitOrderEvent)
                    .Then(context =>
                    {
                        context.Instance.OrderNumber = context.Data.OrderNumber;
                        context.Instance.Amount = context.Data.Amount;
                        context.Instance.SubmittedAt = DateTime.UtcNow;
                    })
                    .TransitionTo(Submitted));

            During(Submitted,
                When(ApproveOrderEvent)
                    .Then(context =>
                    {
                        context.Instance.ApprovedAt = DateTime.UtcNow;
                        context.Instance.ApprovedBy = context.Data.ApprovedBy;
                    })
                    .TransitionTo(Approved),
                When(CancelOrderEvent)
                    .Then(context =>
                    {
                        context.Instance.CancelledAt = DateTime.UtcNow;
                        context.Instance.CancelReason = context.Data.Reason;
                    })
                    .TransitionTo(Cancelled)
                    .Finalize());

            During(Approved,
                When(CompletePaymentEvent)
                    .Then(context =>
                    {
                        context.Instance.PaidAt = DateTime.UtcNow;
                        context.Instance.PaymentReference = context.Data.PaymentReference;
                    })
                    .TransitionTo(Paid)
                    // Send command to Email Service
                    .Send(context => new SendEmailCommand
                    {
                        OrderId = context.Instance.CorrelationId,
                        ToEmail = "customer@example.com",
                        Subject = $"Order {context.Instance.OrderNumber} Payment Confirmed",
                        Body = $"Your payment of {context.Instance.Amount:C} has been confirmed."
                    }),
                When(CancelOrderEvent)
                    .Then(context =>
                    {
                        context.Instance.CancelledAt = DateTime.UtcNow;
                        context.Instance.CancelReason = context.Data.Reason;
                    })
                    .TransitionTo(Cancelled)
                    .Finalize());

            During(Paid,
                When(EmailSentEvent)
                    .Then(context =>
                    {
                        context.Instance.EmailSentAt = context.Data.SentAt;
                    })
                    .TransitionTo(Notified)
                    .Finalize());

            SetCompletedWhenFinalized();
        }
    }
}

