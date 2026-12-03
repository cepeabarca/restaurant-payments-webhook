using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PaymentsWebhook.Api.Contracts;
using PaymentsWebhook.Application.Payments.Receive;

namespace PaymentsWebhook.Api.Endpoints;

public static class PaymentWebhookEndpoints
{
    public const string Route = "/webhooks/payments";

    public static IEndpointRouteBuilder MapPaymentWebhook(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(Route, HandleAsync)
            .WithName("ReceivePaymentWebhook")
            .WithSummary("Receives a payment event and enqueues it for asynchronous processing.");
        return endpoints;
    }

    private static async Task<Results<Accepted<PaymentWebhookResponse>, Ok<PaymentWebhookResponse>, ValidationProblem, NotFound<ProblemDetails>>>
        HandleAsync(PaymentWebhookRequest request, IReceivePaymentHandler handler, CancellationToken cancellationToken) =>
        await handler.HandleAsync(request.ToCommand(), cancellationToken) switch
        {
            PaymentAccepted accepted => ToAccepted(accepted),
            DuplicatePayment duplicate => ToDuplicate(duplicate),
            InvalidPayment invalid => TypedResults.ValidationProblem(invalid.Errors),
            OrderNotFound notFound => TypedResults.NotFound(OrderProblems.NotFound(notFound.OrderId)),
        };

    private static Accepted<PaymentWebhookResponse> ToAccepted(PaymentAccepted accepted)
    {
        var orderUrl = OrderEndpoints.UrlFor(accepted.Event.OrderId);
        PaymentWebhookResponse response = new PaymentAcceptedResponse(PaymentEventView.From(accepted.Event), orderUrl);
        return TypedResults.Accepted(orderUrl, response);
    }

    private static Ok<PaymentWebhookResponse> ToDuplicate(DuplicatePayment duplicate)
    {
        var orderUrl = OrderEndpoints.UrlFor(duplicate.Event.OrderId);
        PaymentWebhookResponse response = new DuplicatePaymentResponse(PaymentEventView.From(duplicate.Event), orderUrl);
        return TypedResults.Ok(response);
    }
}
