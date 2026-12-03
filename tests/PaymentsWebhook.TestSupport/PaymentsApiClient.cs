using System.Net.Http.Json;
using System.Text.Json;

namespace PaymentsWebhook.TestSupport;

public sealed class PaymentsApiClient(HttpClient httpClient)
{
    public const string WebhookRoute = "/webhooks/payments";

    private static readonly TimeSpan ProcessingTimeout = TimeSpan.FromSeconds(10);
    private static readonly TimeSpan PollingDelay = TimeSpan.FromMilliseconds(50);

    public static JsonSerializerOptions JsonOptions { get; } = new(JsonSerializerDefaults.Web);

    public HttpClient Http => httpClient;

    public Task<HttpResponseMessage> PostPaymentAsync(
        string eventId,
        int orderId,
        decimal amount,
        string status,
        CancellationToken cancellationToken) =>
        httpClient.PostAsJsonAsync(WebhookRoute, new { eventId, orderId, amount, status }, cancellationToken);

    public async Task<OrderBody> GetOrderAsync(int orderId, CancellationToken cancellationToken) =>
        await httpClient.GetFromJsonAsync<OrderBody>($"/orders/{orderId}", JsonOptions, cancellationToken)
        ?? throw new InvalidOperationException($"Order {orderId} returned an empty body.");

    public Task<OrderBody> WaitForProcessedEventsAsync(
        int orderId,
        int expectedEventCount,
        CancellationToken cancellationToken) =>
        WaitForOrderAsync(
            orderId,
            order => HasProcessedEvents(order, expectedEventCount),
            cancellationToken);

    public Task<OrderBody> WaitForOrderStateAsync(
        int orderId,
        int expectedEventCount,
        string expectedStatus,
        CancellationToken cancellationToken) =>
        WaitForOrderAsync(
            orderId,
            order => HasProcessedEvents(order, expectedEventCount) && order.Status == expectedStatus,
            cancellationToken);

    private static bool HasProcessedEvents(OrderBody order, int expectedEventCount) =>
        order.Payments.Length == expectedEventCount
        && order.Payments.All(payment => payment.ProcessingState == "processed");

    public async Task<OrderBody> WaitForOrderAsync(
        int orderId,
        Func<OrderBody, bool> condition,
        CancellationToken cancellationToken)
    {
        var deadline = DateTimeOffset.UtcNow + ProcessingTimeout;
        var order = await GetOrderAsync(orderId, cancellationToken);
        while (!condition(order) && DateTimeOffset.UtcNow < deadline)
        {
            await Task.Delay(PollingDelay, cancellationToken);
            order = await GetOrderAsync(orderId, cancellationToken);
        }

        return condition(order)
            ? order
            : throw new TimeoutException($"Order {orderId} did not reach the expected state. Last state: {order}");
    }
}
