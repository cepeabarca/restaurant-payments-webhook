using PaymentsWebhook.Domain.Orders;

namespace PaymentsWebhook.Application.Abstractions;

public interface IOrderRepository
{
    Task<Order?> FindByIdAsync(int orderId, CancellationToken cancellationToken);

    Task<bool> ExistsAsync(int orderId, CancellationToken cancellationToken);
}
