using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Application.Payments.Receive;

namespace PaymentsWebhook.Application.Orders.GetOrderDetails;

public interface IGetOrderDetailsHandler
{
    Task<OrderLookupResult> HandleAsync(int orderId, CancellationToken cancellationToken);
}

public sealed class GetOrderDetailsHandler(IOrderDetailsReader reader) : IGetOrderDetailsHandler
{
    public async Task<OrderLookupResult> HandleAsync(int orderId, CancellationToken cancellationToken) =>
        await reader.FindAsync(orderId, cancellationToken) switch
        {
            { } details => details,
            null => new OrderNotFound(orderId),
        };
}
