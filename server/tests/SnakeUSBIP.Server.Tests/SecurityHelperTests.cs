using System.IO;
using System.Text.Json;
using SnakeUSBIP.Server.Services;
using Xunit;

namespace SnakeUSBIP.Server.Tests;

public class SecurityHelperTests
{
    [Theory]
    [InlineData("1-1", true)]
    [InlineData("1-2.3", true)]
    [InlineData("2-1.4.7", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("1-1; rm -rf", false)]
    [InlineData("1-1 & calc.exe", false)]
    [InlineData("invalid", false)]
    [InlineData("1-", false)]
    public void IsValidBusId_ValidatesCorrectly(string? busId, bool expected)
    {
        bool result = SecurityHelper.IsValidBusId(busId);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("1-1", "1-1")]
    [InlineData("1-1;calc", "1-1calc")]
    [InlineData("test$(id)", "testid")]
    [InlineData(null, "")]
    [InlineData("", "")]
    [InlineData("safe-bus_id.1", "safe-bus_id.1")]
    public void SanitizeArgument_RemovesUnsafeCharacters(string? input, string expected)
    {
        string result = SecurityHelper.SanitizeArgument(input);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(@"C:\Tools\test.txt", true)]
    [InlineData(@"..\..\Windows\system32", false)]
    [InlineData(@"C:\dir;rmdir", false)]
    [InlineData(@"C:\dir&calc", false)]
    [InlineData(null, false)]
    [InlineData("", false)]
    public void IsSafePath_DetectsTraversalsAndInjections(string? path, bool expected)
    {
        bool result = SecurityHelper.IsSafePath(path);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void UpdateService_OffersUsbAnywhereServer() =>
        Assert.Equal("oscarlosu-lab/USBAnywhere-Server", UpdateService.GITHUB_REPO);

    [Fact]
    public void UpdateService_PortableUpdate_StartsUsbAnywhere_OrThisProgramIfItIsMissing()
    {
        var script = UpdateService.BuildPortableUpdateScript(42, @"C:\t\x", @"C:\app", @"C:\app\SnakeUSBIP-Server.exe", @"C:\t\p.zip");

        int adopt = script.IndexOf(@"""C:\app\USBAnywhere-Server.exe"" --adopt-snakeusbip", StringComparison.Ordinal);
        int start = script.IndexOf(@"start """" ""C:\app\USBAnywhere-Server.exe""", StringComparison.Ordinal);
        int old = script.IndexOf(@"start """" ""C:\app\SnakeUSBIP-Server.exe""", StringComparison.Ordinal);
        Assert.True(adopt > 0 && start > adopt && old > start);
        Assert.Contains(@"if not exist ""C:\app\USBAnywhere-Server.exe"" goto old", script);
    }

    [Fact]
    public void UpdateService_SelectServerAsset_PrefersServerSetupExe()
    {
        using var doc = JsonDocument.Parse(
            """
            [
              {"name":"USBAnywhere_Setup_v1.2.0.exe","browser_download_url":"https://example.com/client.exe"},
              {"name":"USBAnywhere-Server_Setup_v1.2.0.exe","browser_download_url":"https://example.com/server.exe"},
              {"name":"SHA256SUMS.txt","browser_download_url":"https://example.com/sums.txt"}
            ]
            """);

        var (url, name) = UpdateService.SelectServerAsset(doc.RootElement, isPortable: false);
        Assert.Equal("USBAnywhere-Server_Setup_v1.2.0.exe", name);
        Assert.Equal("https://example.com/server.exe", url);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UpdateService_SelectServerAsset_NeverPicksOtherPlatforms(bool isPortable)
    {
        using var doc = JsonDocument.Parse(
            """
            [
              {"name":"USBAnywhere-Server-macOS-App-v9.0.0.zip","browser_download_url":"https://example.com/mac.zip"},
              {"name":"USBAnywhere-Server-Linux-v9.0.0.zip","browser_download_url":"https://example.com/linux.zip"},
              {"name":"USBAnywhere-Server_Setup_v9.0.0.exe","browser_download_url":"https://example.com/setup.exe"}
            ]
            """);

        var (_, name) = UpdateService.SelectServerAsset(doc.RootElement, isPortable);
        Assert.Equal("USBAnywhere-Server_Setup_v9.0.0.exe", name);
    }

    [Fact]
    public void UpdateService_SelectServerAsset_PortablePicksWindowsServerZip()
    {
        using var doc = JsonDocument.Parse(
            """
            [
              {"name":"USBAnywhere-Server-macOS-App-v9.0.0.zip","browser_download_url":"https://example.com/mac.zip"},
              {"name":"USBAnywhere_v9.0.0_Portable_win-x64.zip","browser_download_url":"https://example.com/all.zip"},
              {"name":"USBAnywhere-Server-v9.0.0-x64-Portable.zip","browser_download_url":"https://example.com/server.zip"},
              {"name":"USBAnywhere-Server_Setup_v9.0.0.exe","browser_download_url":"https://example.com/setup.exe"}
            ]
            """);

        var (_, name) = UpdateService.SelectServerAsset(doc.RootElement, isPortable: true);
        Assert.Equal("USBAnywhere-Server-v9.0.0-x64-Portable.zip", name);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UpdateService_SelectServerAsset_RejectsPackagesOfAnotherProduct(bool isPortable)
    {
        using var doc = JsonDocument.Parse(
            """
            [
              {"name":"SnakeUSBIP-Server_Setup_v9.0.0.exe","browser_download_url":"https://example.com/s.exe"},
              {"name":"OtherProduct-Server-v9.0.0-x64-Portable.zip","browser_download_url":"https://example.com/o.zip"},
              {"name":"OtherProduct-Server_Setup_v9.0.0.exe","browser_download_url":"https://example.com/o.exe"}
            ]
            """);

        var (url, name) = UpdateService.SelectServerAsset(doc.RootElement, isPortable);
        Assert.Null(url);
        Assert.Null(name);
    }

    [Fact]
    public void ApplyOwnerOnlyAcl_ProtectsFileAndRemovesInheritedRules()
    {
        if (!OperatingSystem.IsWindows()) return;
        string tmp = Path.Combine(Path.GetTempPath(), $"snakeusbip_acl_{Guid.NewGuid():N}.json");
        File.WriteAllText(tmp, "{}");
        try
        {
            SecurityHelper.ApplyOwnerOnlyAcl(tmp);
            var acl = new FileInfo(tmp).GetAccessControl();
            Assert.True(acl.AreAccessRulesProtected);
            var rules = acl.GetAccessRules(true, false, typeof(System.Security.Principal.SecurityIdentifier));
            Assert.NotEmpty(rules);
        }
        finally
        {
            if (File.Exists(tmp)) File.Delete(tmp);
        }
    }
}
