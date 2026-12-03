using System.ComponentModel.DataAnnotations;

namespace PaymentsWebhook.Api.Security;

public sealed class WebhookSecretOptions
{
    public const string SectionName = "Webhook";

    public const string HeaderName = "X-Webhook-Secret";

    [Required(AllowEmptyStrings = false)]
    public string Secret { get; init; } = string.Empty;

    public string[] PublicPathPrefixes { get; init; } = ["/health", "/openapi"];
}
