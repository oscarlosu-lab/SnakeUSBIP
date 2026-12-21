using System;
using System.IO;
using System.Text.Json;
using SnakeUSBIP.Models;
using SnakeUSBIP.Services;
using SnakeUSBIP.Services.Interfaces;
using Xunit;

namespace SnakeUSBIP.Tests;

public class ClientStartupAndNotificationTests
{
    private sealed class FakeConfigService : IConfigService
    {
        private AppConfig _config;
        public FakeConfigService(AppConfig config) => _config = config;
        public AppConfig Load() => _config;
        public void Save(AppConfig config) => _config = config;
        public void SetLanguage(string language) => _config.Language = language;
        public string ConfigPath => Path.Combine(Path.GetTempPath(), "fake_config.json");
    }

    [Fact]
    public void BuildStartupCommand_QuotesExecutableAndPassesMinimized()
    {
        var cmd = ClientStartupService.BuildStartupCommand(@"C:\Program Files\SnakeUSBIP\SnakeUSBIP.exe");
        Assert.Equal("\"C:\\Program Files\\SnakeUSBIP\\SnakeUSBIP.exe\" --minimized", cmd);

        Assert.Throws<ArgumentException>(() => ClientStartupService.BuildStartupCommand("   "));
    }

    [Fact]
    public void AppConfig_DefaultsAndSerialization_IncludeStartupAndNotifications()
    {
        var cfg = new AppConfig();
        Assert.False(cfg.StartWithWindows);
        Assert.True(cfg.ShowNotifications);

        var json = JsonSerializer.Serialize(new AppConfig { StartWithWindows = true, ShowNotifications = false });
        var roundTrip = JsonSerializer.Deserialize<AppConfig>(json);
        Assert.NotNull(roundTrip);
        Assert.True(roundTrip!.StartWithWindows);
        Assert.False(roundTrip.ShowNotifications);
    }

    [Fact]
    public void NotificationService_RespectsShowNotificationsToggle()
    {
        var disabled = new NotificationService(new FakeConfigService(new AppConfig { ShowNotifications = false }));
        Assert.False(disabled.ShouldDisplayNotifications());
        disabled.ShowNotification("Title", "Body"); // safe no-op

        var enabled = new NotificationService(new FakeConfigService(new AppConfig { ShowNotifications = true }));
        Assert.True(enabled.ShouldDisplayNotifications());
    }
}
