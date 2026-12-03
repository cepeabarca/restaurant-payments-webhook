using PaymentsWebhook.Domain.Common;
using PaymentsWebhook.Domain.Payments;
using Shouldly;

namespace PaymentsWebhook.UnitTests.Domain;

public sealed class ValueObjectTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-0.01)]
    [InlineData(-200)]
    public void PaymentAmount_must_be_greater_than_zero(decimal value)
    {
        Should.Throw<DomainException>(() => PaymentAmount.From(value));
    }

    [Fact]
    public void PaymentAmount_rejects_more_than_two_decimal_places()
    {
        Should.Throw<DomainException>(() => PaymentAmount.From(10.001m));
    }

    [Fact]
    public void PaymentAmounts_with_same_value_are_equal()
    {
        PaymentAmount.From(200.00m).ShouldBe(PaymentAmount.From(200m));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EventId_cannot_be_blank(string value)
    {
        Should.Throw<DomainException>(() => EventId.From(value));
    }

    [Fact]
    public void EventId_cannot_exceed_max_length()
    {
        Should.Throw<DomainException>(() => EventId.From(new string('x', EventId.MaxLength + 1)));
    }

    [Theory]
    [InlineData("approved", PaymentStatus.Approved)]
    [InlineData("APPROVED", PaymentStatus.Approved)]
    [InlineData("rejected", PaymentStatus.Rejected)]
    public void PaymentStatusParser_accepts_known_statuses_case_insensitively(string value, PaymentStatus expected)
    {
        PaymentStatusParser.TryParse(value, out var status).ShouldBeTrue();
        status.ShouldBe(expected);
    }

    [Theory]
    [InlineData("refunded")]
    [InlineData("0")]
    [InlineData("")]
    [InlineData(null)]
    public void PaymentStatusParser_rejects_unknown_statuses(string? value)
    {
        PaymentStatusParser.TryParse(value, out _).ShouldBeFalse();
    }
}
