namespace PaymentsWebhook.Domain.Orders;

public enum OrderStatus
{
    Pending,
    PartiallyPaid,
    Paid,
    Overpaid,
}
