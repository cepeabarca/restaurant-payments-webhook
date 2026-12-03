using System.Text.Json;
using System.Text.Json.Serialization;
using PaymentsWebhook.Api.Endpoints;
using PaymentsWebhook.Api.Queue;
using PaymentsWebhook.Api.Security;
using PaymentsWebhook.Application;
using PaymentsWebhook.Application.Abstractions;
using PaymentsWebhook.Application.Payments.Process;
using PaymentsWebhook.Infrastructure;
using PaymentsWebhook.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddOptions<WebhookSecretOptions>()
    .Bind(builder.Configuration.GetSection(WebhookSecretOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddOptions<PaymentQueueSettings>()
    .Bind(builder.Configuration.GetSection(PaymentQueueSettings.SectionName));

builder.Services.AddSingleton<PaymentEventQueueSignal>();
builder.Services.AddSingleton<IPaymentEventEnqueuedNotifier>(sp => sp.GetRequiredService<PaymentEventQueueSignal>());
builder.Services.AddHostedService<PaymentEventQueueWorker>();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)));
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseMiddleware<WebhookSecretMiddleware>();

app.MapOpenApi();
app.MapHealthChecks("/health");
app.MapPaymentWebhook();
app.MapOrders();

await app.Services.InitializeDatabaseAsync(app.Lifetime.ApplicationStopping);
await app.RunAsync();
