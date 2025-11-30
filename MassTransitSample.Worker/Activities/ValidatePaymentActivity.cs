using MassTransit;
using MassTransitSample.Saga.Contracts;
using MassTransitSample.Worker.Services;

namespace MassTransitSample.Worker.Activities;

public class ValidatePaymentActivity : IExecuteActivity<ValidatePayment>
{
    private readonly PaymentServiceClient _paymentClient;
    private readonly IPublishEndpoint _publishEndpoint;

    public ValidatePaymentActivity(PaymentServiceClient paymentClient, IPublishEndpoint publishEndpoint)
    {
        _paymentClient = paymentClient;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<ExecutionResult> Execute(ExecuteContext<ValidatePayment> context)
    {
        var validatePayment = context.Arguments;

        // Gọi gRPC service để xác thực thanh toán
        var (isValid, paymentId, message) = await _paymentClient.ValidatePaymentAsync(
            validatePayment.OrderId,
            validatePayment.PaymentMethod,
            validatePayment.Amount
        );

        // Publish kết quả về State Machine
        await _publishEndpoint.Publish(new PaymentValidated
        {
            OrderId = validatePayment.OrderId,
            IsValid = isValid,
            PaymentId = paymentId,
            Message = message
        });

        return context.Completed();
    }
}


