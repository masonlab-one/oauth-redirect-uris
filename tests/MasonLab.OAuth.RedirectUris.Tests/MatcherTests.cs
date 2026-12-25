namespace MasonLab.OAuth.RedirectUris.Tests;

public sealed class MatcherTests
{
    [Theory]
    [InlineData("https://app.example.com/callback", "https://app.example.com/callback")]
    [InlineData("com.example.app:/callback", "com.example.app:/callback")]
    [InlineData("http://127.0.0.1/callback", "http://127.0.0.1:51004/callback")]
    [InlineData("http://127.0.0.1:8080/callback", "http://127.0.0.1:51004/callback")]
    [InlineData("http://[::1]/callback", "http://[::1]:61234/callback")]
    [InlineData("http://127.0.0.1/callback?state=x", "http://127.0.0.1:5000/callback?state=x")]
    public void Matches(string registered, string requested) =>
        Assert.True(RedirectUriMatcher.Matches(registered, requested));

    [Theory]
    [InlineData("https://app.example.com/callback", "https://app.example.com/callback/")]
    [InlineData("https://app.example.com/callback", "https://APP.example.com/callback")]
    [InlineData("https://app.example.com/callback", "https://app.example.com:443/callback")]
    [InlineData("https://app.example.com/callback", "https://app.example.com/callback?x=1")]
    [InlineData("https://app.example.com:8443/callback", "https://app.example.com:9443/callback")]
    [InlineData("http://127.0.0.1/callback", "http://127.0.0.1:5000/other")]
    [InlineData("http://127.0.0.1/callback", "http://[::1]:5000/callback")]
    [InlineData("http://127.0.0.1/callback", "http://127.0.0.1:5000/callback#x")]
    [InlineData("http://127.0.0.1/callback", "http://a@127.0.0.1:5000/callback")]
    [InlineData("http://127.0.0.1/a/b", "http://127.0.0.1:5000/a/x/../b")]
    [InlineData("http://127.0.0.1/~app", "http://127.0.0.1:5000/%7Eapp")]
    [InlineData("http://localhost/callback", "http://localhost:5000/callback")]
    [InlineData("https://127.0.0.1/callback", "https://127.0.0.1:5000/callback")]
    [InlineData(null, "https://app.example.com/callback")]
    [InlineData("https://app.example.com/callback", null)]
    public void Does_not_match(string? registered, string? requested) =>
        Assert.False(RedirectUriMatcher.Matches(registered, requested));

    [Fact]
    public void Localhost_ignores_the_port_when_the_policy_allows_the_name() =>
        Assert.True(RedirectUriMatcher.Matches(
            "http://localhost/callback", "http://localhost:5000/callback", new RedirectUriPolicy { AllowLocalhostName = true }));

    [Fact]
    public void Matches_any_registered_uri()
    {
        string[] registered = ["https://app.example.com/callback", "http://127.0.0.1/callback"];
        Assert.True(RedirectUriMatcher.MatchesAny(registered, "http://127.0.0.1:5000/callback"));
        Assert.False(RedirectUriMatcher.MatchesAny(registered, "https://evil.example.com/callback"));
        Assert.Throws<ArgumentNullException>(() => RedirectUriMatcher.MatchesAny(null!, "x"));
    }
}
