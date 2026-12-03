using Microsoft.AspNetCore.Mvc;

namespace PaymentsWebhook.Api.Endpoints;

internal static class OrderProblems
{
    public static ProblemDetails NotFound(int orderId) => new()
    {
        Status = StatusCodes.Status404NotFound,
        Title = "Order not found",
        Detail = $"Order {orderId} does not exist.",
    };
}
