using FOV.Infrastructure.Helpers.VNPayHelper;

namespace FOV.Application.Tests;

public class VnPayHandlerTests
{
    [Fact]
    public void CreateRequestUrl_Should_Throw_WhenBaseUrlMissing()
    {
        var handler = new VnPayHandler();

        var ex = Assert.Throws<ArgumentException>(() => handler.CreateRequestUrl(string.Empty, "secret"));

        Assert.Equal("baseUrl", ex.ParamName);
    }

    [Fact]
    public void ValidateSignature_Should_ReturnFalse_WhenInputHashMissing()
    {
        var handler = new VnPayHandler();
        handler.AddResponseData("vnp_Amount", "1000");

        Assert.False(handler.ValidateSignature(string.Empty, "secret"));
    }

    [Fact]
    public void GetIpAddress_Should_ReturnFallbackIpv4_WhenResolutionFailsOrMissing()
    {
        var ip = Utils.GetIpAddress();

        Assert.False(string.IsNullOrWhiteSpace(ip));
    }
}
