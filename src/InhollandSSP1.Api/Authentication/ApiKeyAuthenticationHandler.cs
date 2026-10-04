using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace InhollandSSP1.Api.Authentication;

public class ApiKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> authenticationOptions,
    ILoggerFactory loggerFactory,
    UrlEncoder encoder,
    IOptions<ApiKeyOptions> apiKeyOptions)
    : AuthenticationHandler<AuthenticationSchemeOptions>(
        authenticationOptions,
        loggerFactory,
        encoder)
{
    public const string SchemeName = "ApiKey";
    private const string HeaderName = "X-API-Key";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(
            HeaderName,
            out var providedValues))
        {
            return Task.FromResult(
                AuthenticateResult.Fail(
                    $"The {HeaderName} header is required."));
        }

        var providedKey = providedValues.ToString();
        var configuredKey = apiKeyOptions.Value.Key;

        if (string.IsNullOrWhiteSpace(configuredKey))
        {
            Logger.LogError("API-key authentication is not configured.");

            return Task.FromResult(
                AuthenticateResult.Fail(
                    "API-key authentication is not configured."));
        }

        if (!KeysMatch(providedKey, configuredKey))
        {
            return Task.FromResult(
                AuthenticateResult.Fail("The API key is invalid."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "ImageJobClient")
        };

        var identity = new ClaimsIdentity(
            claims,
            SchemeName);

        var principal = new ClaimsPrincipal(identity);

        var ticket = new AuthenticationTicket(
            principal,
            SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    private static bool KeysMatch(
        string providedKey,
        string configuredKey)
    {
        var providedBytes = Encoding.UTF8.GetBytes(providedKey);
        var configuredBytes = Encoding.UTF8.GetBytes(configuredKey);

        return providedBytes.Length == configuredBytes.Length
            && CryptographicOperations.FixedTimeEquals(
                providedBytes, configuredBytes);
    }
}
