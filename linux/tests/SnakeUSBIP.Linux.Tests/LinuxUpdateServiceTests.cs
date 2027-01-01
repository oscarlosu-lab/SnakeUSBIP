using SnakeUSBIP.Linux.Services;
using SnakeUSBIP.Services;
using Xunit;

namespace SnakeUSBIP.Linux.Tests;

public class LinuxUpdateServiceTests
{
    private static readonly DateTime Now = new(2026, 12, 31, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ParseLatestReleaseJson_ExtractsLinuxAssetAndSums()
    {
        const string json = """
        {
          "tag_name": "v4.2.0",
          "html_url": "https://github.com/oscarlosu-lab/SnakeUSBIP/releases/tag/v4.2.0",
          "assets": [
            { "name": "SnakeUSBIP-4.2.0-x86_64.AppImage", "browser_download_url": "https://github.com/oscarlosu-lab/SnakeUSBIP/releases/download/v4.2.0/SnakeUSBIP-4.2.0-x86_64.AppImage" },
            { "name": "SHA256SUMS.txt", "browser_download_url": "https://github.com/oscarlosu-lab/SnakeUSBIP/releases/download/v4.2.0/SHA256SUMS.txt" }
          ]
        }
        """;

        var info = LinuxUpdateService.ParseLatestReleaseJson(json, "4.0.0");
        Assert.True(info.UpdateAvailable);
        Assert.Equal("4.2.0", info.LatestVersion);
        Assert.Equal("SnakeUSBIP-4.2.0-x86_64.AppImage", info.AssetName);
        Assert.NotNull(info.Sha256SumsUrl);
    }

    [Fact]
    public void ParseExpectedSha256_MatchesExactAsset()
    {
        const string sums = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa  SnakeUSBIP-4.2.0-x86_64.AppImage\n";
        Assert.Equal(
            "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
            LinuxUpdateService.ParseExpectedSha256(sums, "SnakeUSBIP-4.2.0-x86_64.AppImage"));
        Assert.Null(LinuxUpdateService.ParseExpectedSha256(sums, "other.AppImage"));
    }

    [Fact]
    public void UpdatePromptPolicy_SnoozeAndSkipBehaveAsExpected()
    {
        var snooze = UpdatePromptPolicy.CreateSnoozeUntil(Now);
        Assert.False(UpdatePromptPolicy.ShouldPromptForUpdate("4.0.0", "v4.2.0", true, "", snooze, Now.AddHours(23), false));
        Assert.True(UpdatePromptPolicy.ShouldPromptForUpdate("4.0.0", "v4.2.0", true, "", snooze, Now.AddHours(24), false));
        Assert.False(UpdatePromptPolicy.ShouldPromptForUpdate("4.0.0", "v4.2.0", true, "4.2.0", null, Now, false));
        Assert.True(UpdatePromptPolicy.ShouldPromptForUpdate("4.0.0", "v4.3.0", true, "4.2.0", null, Now, false));
    }

    [Fact]
    public void DefaultRepo_PointsToUSBAnywhere_AndParsesBridgeRelease()
    {
        Assert.Equal("oscarlosu-lab/USBAnywhere", LinuxUpdateService.DefaultRepo);

        const string json = """
        {
          "tag_name": "v4.0.1",
          "html_url": "https://github.com/oscarlosu-lab/USBAnywhere/releases/tag/v4.0.1",
          "assets": [
            { "name": "USBAnywhere-Linux-linux-x64-v4.0.1.tar.gz", "browser_download_url": "https://github.com/oscarlosu-lab/USBAnywhere/releases/download/v4.0.1/USBAnywhere-Linux-linux-x64-v4.0.1.tar.gz" },
            { "name": "SHA256SUMS.txt", "browser_download_url": "https://github.com/oscarlosu-lab/USBAnywhere/releases/download/v4.0.1/SHA256SUMS.txt" }
          ]
        }
        """;

        var info = LinuxUpdateService.ParseLatestReleaseJson(json, "2.0.2");
        Assert.True(info.UpdateAvailable);
        Assert.Equal("2.0.2", info.CurrentVersion);
        Assert.Equal("4.0.1", info.LatestVersion);
        Assert.Equal("USBAnywhere-Linux-linux-x64-v4.0.1.tar.gz", info.AssetName);
        Assert.True(LinuxUpdateService.IsTrustedDownloadUrl(info.DownloadUrl));
        Assert.True(LinuxUpdateService.IsTrustedDownloadUrl(info.Sha256SumsUrl));

        const string sums = "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb  USBAnywhere-Linux-linux-x64-v4.0.1.tar.gz\n";
        Assert.Equal(
            "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb",
            LinuxUpdateService.ParseExpectedSha256(sums, info.AssetName!));

        const string debJson = """
        {
          "tag_name": "v4.0.1",
          "assets": [
            { "name": "usbanywhere_4.0.1_amd64.deb", "browser_download_url": "https://github.com/oscarlosu-lab/USBAnywhere/releases/download/v4.0.1/usbanywhere_4.0.1_amd64.deb" },
            { "name": "SHA256SUMS.txt", "browser_download_url": "https://github.com/oscarlosu-lab/USBAnywhere/releases/download/v4.0.1/SHA256SUMS.txt" }
          ]
        }
        """;
        Assert.Equal("usbanywhere_4.0.1_amd64.deb", LinuxUpdateService.ParseLatestReleaseJson(debJson, "2.0.2").AssetName);
    }
}
