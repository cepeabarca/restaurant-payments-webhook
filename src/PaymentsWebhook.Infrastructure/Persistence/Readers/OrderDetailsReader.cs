using Microsoft.EntityFrameworkCore;
using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Application.Orders.GetOrderDetails;

namespace PaymentsWebhook.Infrastructure.Persistence.Readers;

internal sealed class OrderDetailsReader(PaymentsDbContext dbContext) : IOrderDetailsReader
{
    public async Task<OrderDetails?> FindAsync(int orderId, CancellationToken cancellationToken)
    {
        var snapshot = await dbContext.Orders
            .AsNoTracking()
            .Where(order => order.Id == orderId)
            .Select(order => new
            {
                Order = order,
                Payments = dbContext.ProcessedEvents.Where(payment => payment.OrderId == order.Id).ToList(),
            })
            .SingleOrDefaultAsync(cancellationToken);

        return snapshot is null ? null : OrderDetails.From(snapshot.Order, snapshot.Payments);
    }
}
