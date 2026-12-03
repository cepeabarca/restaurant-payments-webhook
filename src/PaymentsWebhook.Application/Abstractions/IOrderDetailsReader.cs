using PaymentsWebhook.Application.Orders.GetOrderDetails;

namespace PaymentsWebhook.Application.Abstractions;

public interface IOrderDetailsReader
{
    Task<OrderDetails?> FindAsync(int orderId, CancellationToken cancellationToken);
}
