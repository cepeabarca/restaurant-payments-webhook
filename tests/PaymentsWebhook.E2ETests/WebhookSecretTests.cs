using System.Net;
using System.Net.Http.Json;
using PaymentsWebhook.TestSupport;
using Shouldly;

namespace PaymentsWebhook.E2ETests;

public sealed class WebhookSecretTests(InMemoryApiFactory factory)
{
    private static readonly object ValidPayment = new { eventId = "evt_secret", orderId = 1042, amount = 1m, status = "rejected" };

    [Fact]
    public async Task Request_without_secret_header_returns_401()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(PaymentsApiClient.WebhookRoute, ValidPayment, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        var problem = await response.ReadBodyAsync<ProblemBody>(TestContext.Current.CancellationToken);
        problem.Detail.ShouldNotBeNull().ShouldContain("X-Webhook-Secret");
    }

    [Fact]
    public async Task Request_with_wrong_secret_returns_401()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Webhook-Secret", "la-esquina-2025");

        var response = await client.PostAsJsonAsync(PaymentsApiClient.WebhookRoute, ValidPayment, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Order_endpoint_is_also_protected()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/orders/1042", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Health_endpoint_is_public()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }
}
