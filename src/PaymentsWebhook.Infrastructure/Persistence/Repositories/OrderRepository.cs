using Microsoft.EntityFrameworkCore;
using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Domain.Orders;

namespace PaymentsWebhook.Infrastructure.Persistence.Repositories;

internal sealed class OrderRepository(PaymentsDbContext dbContext) : IOrderRepository
{
    public Task<Order?> FindByIdAsync(int orderId, CancellationToken cancellationToken) =>
        dbContext.Orders.SingleOrDefaultAsync(order => order.Id == orderId, cancellationToken);

    public Task<bool> ExistsAsync(int orderId, CancellationToken cancellationToken) =>
        dbContext.Orders.AnyAsync(order => order.Id == orderId, cancellationToken);
}
