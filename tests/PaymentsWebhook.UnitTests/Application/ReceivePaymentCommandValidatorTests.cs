using PaymentsWebhook.Application.Payments.Receive;
using PaymentsWebhook.Domain.Payments;
using Shouldly;

namespace PaymentsWebhook.UnitTests.Application;

public sealed class ReceivePaymentCommandValidatorTests
{
    private readonly ReceivePaymentCommandValidator validator = new();

    [Fact]
    public void Valid_command_becomes_a_payment_notification()
    {
        var result = validator.Validate(new ReceivePaymentCommand("evt_001", 1042, 200.00m, "approved"));

        var notification = result.Value.ShouldBeOfType<PaymentNotification>();
        notification.EventId.Value.ShouldBe("evt_001");
        notification.OrderId.ShouldBe(1042);
        notification.Amount.Value.ShouldBe(200.00m);
        notification.Status.ShouldBe(PaymentStatus.Approved);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Amount_of_zero_or_less_is_invalid(decimal amount)
    {
        var errors = InvalidErrorsFor(new ReceivePaymentCommand("evt_001", 1042, amount, "approved"));

        errors.ShouldContainKey("amount");
    }

    [Fact]
    public void Amount_with_more_than_two_decimals_is_invalid()
    {
        var errors = InvalidErrorsFor(new ReceivePaymentCommand("evt_001", 1042, 1.999m, "approved"));

        errors.ShouldContainKey("amount");
    }

    [Fact]
    public void Unknown_status_is_invalid()
    {
        var errors = InvalidErrorsFor(new ReceivePaymentCommand("evt_001", 1042, 10m, "refunded"));

        errors["status"].Single().ShouldContain("approved, rejected");
    }

    [Fact]
    public void Every_missing_field_is_reported()
    {
        var errors = InvalidErrorsFor(new ReceivePaymentCommand(null, null, null, null));

        errors.Keys.ShouldBe(["eventId", "orderId", "amount", "status"], ignoreOrder: true);
    }

    [Fact]
    public void Non_positive_order_id_is_invalid()
    {
        var errors = InvalidErrorsFor(new ReceivePaymentCommand("evt_001", 0, 10m, "approved"));

        errors.ShouldContainKey("orderId");
    }

    private IReadOnlyDictionary<string, string[]> InvalidErrorsFor(ReceivePaymentCommand command) =>
        validator.Validate(command).Value.ShouldBeOfType<InvalidPayment>().Errors;
}
