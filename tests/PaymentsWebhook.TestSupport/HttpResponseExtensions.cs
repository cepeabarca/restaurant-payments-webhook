using System.Net.Http.Json;

namespace PaymentsWebhook.TestSupport;

public static class HttpResponseExtensions
{
    public static async Task<TBody> ReadBodyAsync<TBody>(this HttpResponseMessage response, CancellationToken cancellationToken) =>
        await response.Content.ReadFromJsonAsync<TBody>(PaymentsApiClient.JsonOptions, cancellationToken)
        ?? throw new InvalidOperationException($"Response body could not be read as {typeof(TBody).Name}.");
}
