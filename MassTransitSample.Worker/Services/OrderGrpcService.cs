using Grpc.Core;
using MassTransit;
using MassTransit.Saga;
using MassTransitSample.Saga.State;
using MassTransitSample.Services.Contracts.Protos;

namespace MassTransitSample.Worker.Services;

public class OrderGrpcService : OrderService.OrderServiceBase
{
    private readonly ILoadSagaRepository<OrderState> _repository;
    private readonly ILogger<OrderGrpcService> _logger;

    public OrderGrpcService(ILoadSagaRepository<OrderState> repository, ILogger<OrderGrpcService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public override async Task<GetOrderResponse> GetOrder(GetOrderRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.OrderId, out var orderId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid Order ID"));
        }

        var instance = await _repository.Load(orderId);

        if (instance == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Order not found"));
        }

        return new GetOrderResponse
        {
            OrderId = instance.CorrelationId.ToString(),
            OrderNumber = instance.OrderNumber ?? "",
            Amount = (double)instance.Amount,
            Status = instance.CurrentState ?? "Unknown",
            Message = $"Order is in state {instance.CurrentState}",
            ApprovedBy = instance.ApprovedBy ?? "",
            PaymentReference = instance.PaymentReference ?? "",
            CancelReason = instance.CancelReason ?? ""
        };
    }
}
