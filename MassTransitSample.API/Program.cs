using MassTransit;
using MassTransitSample.Saga.Contracts;
using MassTransitSample.Services.Contracts.Protos;
using Grpc.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// Add gRPC Client
builder.Services.AddGrpcClient<OrderService.OrderServiceClient>(o =>
{
    var grpcEndpoint = builder.Configuration["GrpcSettings:WorkerEndpoint"] ?? "http://localhost:5002";
    o.Address = new Uri(grpcEndpoint);
});

builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
        var rabbitUser = builder.Configuration["RabbitMQ:Username"] ?? "guest";
        var rabbitPass = builder.Configuration["RabbitMQ:Password"] ?? "guest";
        
        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUser);
            h.Password(rabbitPass);
        });
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/orders", async (SubmitOrderRequest request, IPublishEndpoint publishEndpoint) =>
{
    var orderId = request.OrderId ?? Guid.NewGuid();

    await publishEndpoint.Publish(new SubmitOrder
    {
        OrderId = orderId,
        OrderNumber = request.OrderNumber,
        Amount = request.Amount
    });

    return Results.Accepted($"/orders/{orderId}", new { orderId });
})
.WithName("SubmitOrder");

app.MapPost("/orders/{orderId:guid}/approve", async (Guid orderId, ApproveOrderRequest request, IPublishEndpoint publishEndpoint) =>
{
    await publishEndpoint.Publish(new ApproveOrder
    {
        OrderId = orderId,
        ApprovedBy = request.ApprovedBy
    });

    return Results.Accepted($"/orders/{orderId}");
})
.WithName("ApproveOrder");

app.MapPost("/orders/{orderId:guid}/pay", async (Guid orderId, CompletePaymentRequest request, IPublishEndpoint publishEndpoint) =>
{
    await publishEndpoint.Publish(new CompletePayment
    {
        OrderId = orderId,
        Amount = request.Amount,
        PaymentReference = request.PaymentReference
    });

    return Results.Accepted($"/orders/{orderId}");
})
.WithName("CompletePayment");

app.MapPost("/orders/{orderId:guid}/cancel", async (Guid orderId, CancelOrderRequest request, IPublishEndpoint publishEndpoint) =>
{
    await publishEndpoint.Publish(new CancelOrder
    {
        OrderId = orderId,
        Reason = request.Reason
    });

    return Results.Accepted($"/orders/{orderId}");
})
.WithName("CancelOrder");


// Endpoint để lấy thông tin đơn hàng qua gRPC
app.MapGet("/orders/{orderId:guid}", async (Guid orderId, OrderService.OrderServiceClient client) =>
{
    try
    {
        var response = await client.GetOrderAsync(new GetOrderRequest { OrderId = orderId.ToString() });
        return Results.Ok(response);
    }
    catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
    {
        return Results.NotFound(new { message = "Order not found" });
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
})
.WithName("GetOrder");

app.Run();

record SubmitOrderRequest(string OrderNumber, decimal Amount, Guid? OrderId = null);
record ApproveOrderRequest(string ApprovedBy);
record CompletePaymentRequest(decimal Amount, string PaymentReference);
record CancelOrderRequest(string Reason);
record NotifyCustomerRequest(string Channel, string Message);
