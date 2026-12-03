using System.Net;
using System.Text;
using PaymentsWebhook.TestSupport;
using Shouldly;

namespace PaymentsWebhook.E2ETests;

public sealed class WebhookValidationTests(InMemoryApiFactory factory)
{
    private readonly PaymentsApiClient api = factory.CreateAuthorizedClient();

    [Theory]
    [InlineData(0)]
    [InlineData(-200)]
    public async Task Amount_of_zero_or_less_returns_400(decimal amount)
    {
        var orderId = await factory.CreateOrderAsync(500m, TestContext.Current.CancellationToken);

        var response = await api.PostPaymentAsync("evt_bad_amount", orderId, amount, "approved", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.ReadBodyAsync<ValidationProblemBody>(TestContext.Current.CancellationToken);
        problem.Errors.ShouldContainKey("amount");
    }

    [Fact]
    public async Task Unknown_status_returns_400()
    {
        var response = await api.PostPaymentAsync("evt_bad_status", 1042, 10m, "refunded", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.ReadBodyAsync<ValidationProblemBody>(TestContext.Current.CancellationToken);
        problem.Errors.ShouldContainKey("status");
    }

    [Fact]
    public async Task Missing_fields_return_400_with_every_error()
    {
        var response = await PostRawAsync("{}");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var problem = await response.ReadBodyAsync<ValidationProblemBody>(TestContext.Current.CancellationToken);
        problem.Errors.Keys.ShouldBe(["eventId", "orderId", "amount", "status"], ignoreOrder: true);
    }

    [Fact]
    public async Task Malformed_json_returns_400()
    {
        var response = await PostRawAsync("{\"eventId\":");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Unknown_order_returns_404()
    {
        var response = await api.PostPaymentAsync("evt_unknown_order", 9_999_999, 10m, "approved", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        var problem = await response.ReadBodyAsync<ProblemBody>(TestContext.Current.CancellationToken);
        problem.Detail.ShouldBe("Order 9999999 does not exist.");
    }

    [Fact]
    public async Task Validation_runs_before_order_lookup()
    {
        var response = await api.PostPaymentAsync("evt_both_wrong", 9_999_999, 0m, "approved", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    private Task<HttpResponseMessage> PostRawAsync(string json) =>
        api.Http.PostAsync(
            PaymentsApiClient.WebhookRoute,
            new StringContent(json, Encoding.UTF8, "application/json"),
            TestContext.Current.CancellationToken);
}
