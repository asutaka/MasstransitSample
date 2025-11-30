using MassTransit;
using MassTransitSample.Saga.Contracts;
using MassTransitSample.Worker.Services;

namespace MassTransitSample.Worker.Activities;

public class CheckInventoryActivity : IExecuteActivity<CheckInventory>
{
    private readonly InventoryServiceClient _inventoryClient;
    private readonly IPublishEndpoint _publishEndpoint;

    public CheckInventoryActivity(InventoryServiceClient inventoryClient, IPublishEndpoint publishEndpoint)
    {
        _inventoryClient = inventoryClient;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<ExecutionResult> Execute(ExecuteContext<CheckInventory> context)
    {
        var checkInventory = context.Arguments;

        // Gọi gRPC service để kiểm tra tồn kho
        var (available, currentStock, message) = await _inventoryClient.CheckStockAsync(
            checkInventory.ProductId,
            checkInventory.Quantity
        );

        // Publish kết quả về State Machine
        await _publishEndpoint.Publish(new InventoryChecked
        {
            OrderId = checkInventory.OrderId,
            Available = available,
            CurrentStock = currentStock,
            Message = message
        });

        return context.Completed();
    }
}


