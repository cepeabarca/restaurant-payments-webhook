using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace PaymentsWebhook.Api.Security;

public sealed class WebhookSecretMiddleware(RequestDelegate next, IOptions<WebhookSecretOptions> options)
{
    private readonly byte[] expectedSecret = Encoding.UTF8.GetBytes(options.Value.Secret);

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsPublicPath(context.Request.Path) || HasValidSecret(context.Request))
        {
            await next(context);
            return;
        }

        await WriteUnauthorizedAsync(context);
    }

    private bool IsPublicPath(PathString path) =>
        options.Value.PublicPathPrefixes.Any(prefix => path.StartsWithSegments(prefix, StringComparison.OrdinalIgnoreCase));

    private bool HasValidSecret(HttpRequest request)
    {
        var providedSecret = request.Headers[WebhookSecretOptions.HeaderName].ToString();
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(providedSecret), expectedSecret);
    }

    private static Task WriteUnauthorizedAsync(HttpContext context) =>
        Results.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Unauthorized",
                detail: $"Missing or invalid '{WebhookSecretOptions.HeaderName}' header.")
            .ExecuteAsync(context);
}
