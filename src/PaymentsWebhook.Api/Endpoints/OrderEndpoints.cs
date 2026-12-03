using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PaymentsWebhook.Api.Contracts;
using PaymentsWebhook.Application.Orders.GetOrderDetails;
using PaymentsWebhook.Application.Payments.Receive;

namespace PaymentsWebhook.Api.Endpoints;

public static class OrderEndpoints
{
    public static string UrlFor(int orderId) => $"/orders/{orderId}";

    public static IEndpointRouteBuilder MapOrders(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/orders/{orderId:int}", HandleAsync)
            .WithName("GetOrder")
            .WithSummary("Returns the order payment status and its payment events.");
        return endpoints;
    }

    private static async Task<Results<Ok<OrderResponse>, NotFound<ProblemDetails>>> HandleAsync(
        int orderId,
        IGetOrderDetailsHandler handler,
        CancellationToken cancellationToken) => await handler.HandleAsync(orderId, cancellationToken) switch
        {
            OrderDetails details => TypedResults.Ok(OrderResponse.From(details)),
            OrderNotFound notFound => TypedResults.NotFound(OrderProblems.NotFound(notFound.OrderId)),
        };
}
