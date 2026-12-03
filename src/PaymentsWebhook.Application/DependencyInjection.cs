using Microsoft.Extensions.DependencyInjection;
using PaymentsWebhook.Application.Orders.GetOrderDetails;
using PaymentsWebhook.Application.Payments.Process;
using PaymentsWebhook.Application.Payments.Receive;
using PaymentsWebhook.Domain.Payments.Policies;

namespace PaymentsWebhook.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IPaymentStatusPolicy, ApprovedPaymentPolicy>();
        services.AddSingleton<IPaymentStatusPolicy, RejectedPaymentPolicy>();
        services.AddSingleton<PaymentStatusPolicyRegistry>();
        services.AddSingleton<ReceivePaymentCommandValidator>();
        services.AddScoped<IReceivePaymentHandler, ReceivePaymentHandler>();
        services.AddScoped<IPaymentEventQueueProcessor, PaymentEventQueueProcessor>();
        services.AddScoped<IGetOrderDetailsHandler, GetOrderDetailsHandler>();
        return services;
    }
}
