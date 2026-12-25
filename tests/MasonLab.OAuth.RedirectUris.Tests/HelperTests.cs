namespace MasonLab.OAuth.RedirectUris.Tests;

public sealed class HelperTests
{
    [Theory]
    [InlineData("https://App.Example.com/callback", "https://app.example.com")]
    [InlineData("https://app.example.com:8443/callback", "https://app.example.com:8443")]
    [InlineData("http://127.0.0.1:5000/callback", "http://127.0.0.1:5000")]
    [InlineData("com.example.app:/callback", "com.example.app:")]
    [InlineData("/callback", null)]
    [InlineData(null, null)]
    public void SourceOf_gives_a_csp_source(string? value, string? expected) =>
        Assert.Equal(expected, RedirectUriRules.SourceOf(value));

    [Theory]
    [InlineData("https://app.example.com", "https://app.example.com")]
    [InlineData("https://App.Example.com/", "https://app.example.com")]
    [InlineData("  https://app.example.com  ", "https://app.example.com")]
    [InlineData("http://127.0.0.1:4200", "http://127.0.0.1:4200")]
    [InlineData("https://app.example.com/path", null)]
    [InlineData("https://app.example.com/?x=1", null)]
    [InlineData("https://app.example.com/#x", null)]
    [InlineData("https://u@app.example.com", null)]
    [InlineData("com.example.app:/", null)]
    [InlineData("app.example.com", null)]
    [InlineData(null, null)]
    public void AsOrigin_accepts_only_an_origin(string? value, string? expected) =>
        Assert.Equal(expected, RedirectUriRules.AsOrigin(value));

    [Theory]
    [InlineData("http://127.0.0.1:5000/cb", true)]
    [InlineData("http://[::1]/cb", true)]
    [InlineData("http://localhost/cb", false)]
    [InlineData("https://127.0.0.1/cb", false)]
    [InlineData("http://10.0.0.1/cb", false)]
    public void IsLoopback(string value, bool expected) =>
        Assert.Equal(expected, RedirectUriRules.IsLoopback(value));

    [Fact]
    public void IsLoopback_counts_localhost_when_allowed() =>
        Assert.True(RedirectUriRules.IsLoopback("http://localhost/cb", new RedirectUriPolicy { AllowLocalhostName = true }));

    [Theory]
    [InlineData("https://app.example.com/cb", false)]
    [InlineData("not a uri", false)]
    public void IsPrivateScheme_is_false_for_web_and_junk(string value, bool expected) =>
        Assert.Equal(expected, RedirectUriRules.IsPrivateScheme(value));

    [Fact]
    public void Strict_policy_loosens_nothing()
    {
        Assert.False(RedirectUriPolicy.Strict.AllowHttpOnAnyHost);
        Assert.False(RedirectUriPolicy.Strict.AllowLocalhostName);
    }
}
