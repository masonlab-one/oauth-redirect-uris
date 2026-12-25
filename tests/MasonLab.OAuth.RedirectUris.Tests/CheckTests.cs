namespace MasonLab.OAuth.RedirectUris.Tests;

public sealed class CheckTests
{
    [Theory]
    [InlineData("https://app.example.com/callback")]
    [InlineData("https://app.example.com:8443/signin-oidc?tenant=a")]
    [InlineData("HTTPS://APP.EXAMPLE.COM/callback")]
    [InlineData("http://127.0.0.1/callback")]
    [InlineData("http://127.0.0.1:51004/callback")]
    [InlineData("http://[::1]:51004/callback")]
    [InlineData("http://127.10.0.3/callback")]
    public void Web_redirects_pass_for_every_client(string value)
    {
        Assert.Null(RedirectUriRules.Check(value, ClientKind.Confidential));
        Assert.Null(RedirectUriRules.Check(value, ClientKind.Public));
    }

    [Theory]
    [InlineData("com.example.app:/oauth2redirect")]
    [InlineData("com.example.app:callback")]
    [InlineData("pk.co.contoso.mobile:/auth")]
    public void Private_schemes_pass_for_public_clients(string value)
    {
        Assert.Null(RedirectUriRules.Check(value, ClientKind.Public));
        Assert.True(RedirectUriRules.IsPrivateScheme(value));
    }

    [Theory]
    [InlineData(null, RedirectUriRefusal.NotAbsolute)]
    [InlineData("", RedirectUriRefusal.NotAbsolute)]
    [InlineData("   ", RedirectUriRefusal.NotAbsolute)]
    [InlineData("/callback", RedirectUriRefusal.NotAbsolute)]
    [InlineData("callback", RedirectUriRefusal.NotAbsolute)]
    [InlineData(" https://app.example.com/callback", RedirectUriRefusal.NotAbsolute)]
    [InlineData("https://app.example.com/callback ", RedirectUriRefusal.NotAbsolute)]
    [InlineData("https://app.example.com/callback#done", RedirectUriRefusal.Fragment)]
    [InlineData("https://app.example.com/callback#", RedirectUriRefusal.Fragment)]
    [InlineData("https://user:pass@app.example.com/callback", RedirectUriRefusal.UserInfo)]
    [InlineData("https://evil.example@app.example.com/callback", RedirectUriRefusal.UserInfo)]
    [InlineData("https://*.example.com/callback", RedirectUriRefusal.Wildcard)]
    [InlineData("https://app.example.com/*", RedirectUriRefusal.Wildcard)]
    [InlineData("http://app.example.com/callback", RedirectUriRefusal.HttpNotLoopback)]
    [InlineData("http://192.168.1.10/callback", RedirectUriRefusal.HttpNotLoopback)]
    [InlineData("http://localhost:5000/callback", RedirectUriRefusal.LocalhostName)]
    [InlineData("javascript:alert(1)", RedirectUriRefusal.UnsafeScheme)]
    [InlineData("data:text/html,hi", RedirectUriRefusal.UnsafeScheme)]
    [InlineData("file:///etc/passwd", RedirectUriRefusal.UnsafeScheme)]
    [InlineData("wss://app.example.com/socket", RedirectUriRefusal.UnsafeScheme)]
    [InlineData("myapp:/callback", RedirectUriRefusal.PrivateSchemeNotReverseDomain)]
    [InlineData("com.example.app://callback", RedirectUriRefusal.PrivateSchemeWithAuthority)]
    public void Refusals_name_the_reason(string? value, RedirectUriRefusal expected)
    {
        Assert.Equal(expected, RedirectUriRules.Check(value, ClientKind.Public));
        Assert.False(RedirectUriRules.IsAllowed(value, ClientKind.Public));
    }

    [Fact]
    public void A_confidential_client_may_not_use_a_private_scheme() =>
        Assert.Equal(
            RedirectUriRefusal.PrivateSchemeForConfidentialClient,
            RedirectUriRules.Check("com.example.app:/callback", ClientKind.Confidential));

    [Fact]
    public void Unsafe_schemes_are_refused_before_the_client_kind_is_judged() =>
        Assert.Equal(RedirectUriRefusal.UnsafeScheme, RedirectUriRules.Check("javascript:alert(1)", ClientKind.Confidential));

    [Theory]
    [InlineData("http://app.example.com/callback")]
    [InlineData("http://dev-box:5000/callback")]
    [InlineData("http://localhost:5000/callback")]
    public void Development_may_allow_http_anywhere(string value) =>
        Assert.Null(RedirectUriRules.Check(value, ClientKind.Confidential, new RedirectUriPolicy { AllowHttpOnAnyHost = true }));

    [Fact]
    public void Localhost_passes_only_when_the_policy_allows_the_name()
    {
        var policy = new RedirectUriPolicy { AllowLocalhostName = true };
        Assert.Null(RedirectUriRules.Check("http://localhost:5000/callback", ClientKind.Public, policy));
        Assert.Equal(
            RedirectUriRefusal.HttpNotLoopback,
            RedirectUriRules.Check("http://localhost.example.com/callback", ClientKind.Public, policy));
    }

    [Fact]
    public void Https_on_localhost_needs_no_policy() =>
        Assert.Null(RedirectUriRules.Check("https://localhost:7001/callback", ClientKind.Confidential));

    [Fact]
    public void Every_refusal_has_a_sentence()
    {
        foreach (var refusal in Enum.GetValues<RedirectUriRefusal>())
        {
            Assert.EndsWith(".", RedirectUriRules.Describe(refusal), StringComparison.Ordinal);
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => RedirectUriRules.Describe((RedirectUriRefusal)99));
    }
}
