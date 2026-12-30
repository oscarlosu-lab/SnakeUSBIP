using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SnakeUSBIP.Models;
using SnakeUSBIP.Services;
using SnakeUSBIP.Services.Interfaces;
using SnakeUSBIP.ViewModels;
using SnakeUSBIP.Views;

using Brushes = System.Windows.Media.Brushes;
using CheckBox = System.Windows.Controls.CheckBox;
using Color = System.Windows.Media.Color;
using ListBox = System.Windows.Controls.ListBox;
using Size = System.Windows.Size;
using TabControl = System.Windows.Controls.TabControl;
using TextBox = System.Windows.Controls.TextBox;

namespace CaptureUI;

internal sealed class InMemoryConfigService : IConfigService
{
    private AppConfig _config = new()
    {
        Language = "en",
        Theme = "dark",
        LastServerIP = "192.0.2.50",
        LastSubnet = "192.0.2.0/24"
    };

    public AppConfig Load() => _config;
    public void Save(AppConfig config) => _config = config;
    public void SetLanguage(string language) => _config.Language = language;
}

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var outDir = args.Length > 0
            ? Path.GetFullPath(args[0])
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "docs", "assets", "captures"));
        Directory.CreateDirectory(outDir);

        var app = new SnakeUSBIP.App();
        app.InitializeComponent();

        var services = new ServiceCollection();
        services.AddLogging(b => b.SetMinimumLevel(LogLevel.Warning));
        services.AddSingleton<IEnvironmentService, EnvironmentService>();
        services.AddSingleton<ILoggerService, LoggerService>();
        services.AddSingleton<IConfigService, InMemoryConfigService>();
        services.AddSingleton<IUsbipService, UsbipService>();
        services.AddSingleton<IUpdateService, UpdateService>();
        services.AddSingleton<IVpnService, VpnService>();
        services.AddSingleton<IDriverService, DriverService>();
        services.AddSingleton<IUsbIdsService, UsbIdsService>();
        services.AddSingleton<ILocalizationService, LocalizationService>();
        services.AddSingleton<IFavoritesService, FavoritesService>();
        services.AddSingleton<IConnectionMonitorService, ConnectionMonitorService>();
        services.AddSingleton<INetworkScanner, NetworkScanner>();
        services.AddSingleton<INotificationService, NotificationService>();
        services.AddSingleton<MainViewModel>();
        services.AddTransient<SnakeUSBIP.MainWindow>();

        var sp = services.BuildServiceProvider();
        var loc = sp.GetRequiredService<ILocalizationService>();
        var cfg = sp.GetRequiredService<IConfigService>();

        // 1. MainWindow Dark Capture
        var mainWindow = sp.GetRequiredService<SnakeUSBIP.MainWindow>();
        PopulateRealHardwareUi(mainWindow);
        mainWindow.Width = 880;
        mainWindow.Height = 820;
        mainWindow.Show();
        mainWindow.UpdateLayout();
        var darkPath = Path.Combine(outDir, "capture_01_mainwindow_dark.png");
        RenderWindowToPng(mainWindow, darkPath, 880, 820);

        // Copy hero frame
        var docsAssets = Directory.GetParent(outDir)?.FullName;
        if (!string.IsNullOrEmpty(docsAssets))
        {
            File.Copy(darkPath, Path.Combine(docsAssets, "app_frame.png"), overwrite: true);
        }

        // 2. Light Theme Capture
        var applyThemeMethod = typeof(SnakeUSBIP.MainWindow).GetMethod("ApplyTheme", BindingFlags.NonPublic | BindingFlags.Instance);
        if (applyThemeMethod != null)
        {
            applyThemeMethod.Invoke(mainWindow, new object[] { "light" });
            mainWindow.UpdateLayout();
            RenderWindowToPng(mainWindow, Path.Combine(outDir, "capture_04_mainwindow_light.png"), 880, 820);
        }

        // 3. SSH Dialog Capture
        var sshDialog = new SshDialog(loc, "en", "192.0.2.50");
        sshDialog.Width = 600;
        sshDialog.Height = 470;
        sshDialog.Show();
        sshDialog.UpdateLayout();
        RenderWindowToPng(sshDialog, Path.Combine(outDir, "capture_02_ssh_dialog.png"), 600, 470);
        sshDialog.Close();

        // 4. VPN Dialog Capture
        var vpnDialog = new VpnDialog(loc, "en");
        PopulateVpnUi(vpnDialog);
        vpnDialog.Width = 500;
        vpnDialog.Height = 420;
        vpnDialog.Show();
        vpnDialog.UpdateLayout();
        RenderWindowToPng(vpnDialog, Path.Combine(outDir, "capture_03_vpn_dialog.png"), 500, 420);
        vpnDialog.Close();

        // 5. Mutual TLS 1.3 Pairing Dialog Capture
        var pairDialog = new PairServerDialog(cfg, "192.0.2.60:3243", loc, "en");
        PopulatePairMtlsUi(pairDialog);
        pairDialog.Width = 560;
        pairDialog.Height = 540;
        pairDialog.Show();
        pairDialog.UpdateLayout();
        RenderWindowToPng(pairDialog, Path.Combine(outDir, "capture_05_mtls_pairing.png"), 560, 540);
        pairDialog.Close();

        mainWindow.Close();
        Console.WriteLine($"SUCCESS: All 5 captures saved to {outDir}");
        Environment.Exit(0);
    }

    private static void PopulateVpnUi(VpnDialog vpn)
    {
        var lblStatusValue = vpn.FindName("lblStatusValue") as TextBlock;
        var listPeers = vpn.FindName("listPeers") as ListBox;
        if (lblStatusValue != null)
        {
            lblStatusValue.Text = "Online (Tailscale VPN)";
            lblStatusValue.Foreground = new SolidColorBrush(Color.FromRgb(0x89, 0xD1, 0x85));
        }
        if (listPeers != null)
        {
            listPeers.Items.Clear();
            var peerBrush = new SolidColorBrush(Color.FromRgb(0x1F, 0x23, 0x28));
            listPeers.Items.Add(new CheckBox { Content = "● rpi-workshop (100.64.0.10) — USB/IP Active (3240)", IsChecked = true, Foreground = peerBrush });
            listPeers.Items.Add(new CheckBox { Content = "● linux-usb-host (100.64.0.11) — USB/IP Active (3240)", IsChecked = true, Foreground = peerBrush });
            listPeers.Items.Add(new CheckBox { Content = "● android-usb-node (100.64.0.12) — mTLS Ready (3243)", IsChecked = false, Foreground = peerBrush });
        }
    }

    private static void PopulatePairMtlsUi(PairServerDialog dlg)
    {
        if (dlg.FindName("tabMutualTls") is TabItem tab && tab.Parent is TabControl tc)
        {
            tc.SelectedItem = tab;
        }
        if (dlg.FindName("txtPcPin") is TextBox txtPcPin)
        {
            txtPcPin.Text = "4F9A 2C71 E80B 6D35 19A4 C0F2 8B6E 317D";
        }
        if (dlg.FindName("txtMtlsHost") is TextBox txtHost)
        {
            txtHost.Text = "192.0.2.60";
        }
        if (dlg.FindName("txtMtlsPort") is TextBox txtPort)
        {
            txtPort.Text = "3243";
        }
        if (dlg.FindName("txtMtlsName") is TextBox txtName)
        {
            txtName.Text = "Android USB Host";
        }
        if (dlg.FindName("txtMtlsServerPin") is TextBox txtServerPin)
        {
            txtServerPin.Text = "A7B3 91D0 54CE 2F88 6B19 D403 7E52 8C11";
        }
        if (dlg.FindName("txtMtlsStatus") is TextBlock txtStatus)
        {
            txtStatus.Text = "Ready to verify server certificate fingerprint and pair via mTLS 1.3 (port 3243).";
        }
    }

    private static void PopulateRealHardwareUi(SnakeUSBIP.MainWindow w)
    {
        var nodeHubs = w.FindName("nodeHubs") as TreeViewItem;
        var nodeConnected = w.FindName("nodeConnected") as TreeViewItem;
        var nodeFavorites = w.FindName("nodeFavorites") as TreeViewItem;
        var txtLog = w.FindName("txtLog") as TextBox;
        var txtServerIP = w.FindName("txtServerIP") as TextBox;

        if (txtServerIP != null) txtServerIP.Text = "192.0.2.50";
        if (w.FindName("lblDriverStatus") is TextBlock drvStatus) drvStatus.Text = "Drivers: ";
        if (w.FindName("lblDriverValue") is TextBlock drvValue) drvValue.Text = "Installed ✓";
        if (w.FindName("txtBanner") is TextBlock banner) banner.Text = "Real hardware connected via WHQL usbip2_ude driver (mTLS 1.3 ready).";

        if (nodeHubs != null)
        {
            nodeHubs.Items.Clear();
            var s1 = new TreeViewItem { Header = "192.0.2.50 (Raspberry Pi 4)  •  0.7 ms", IsExpanded = true };
            s1.Items.Add(new TreeViewItem { Header = "1-1: SanDisk Cruzer Blade (0781:5567)  [Storage]" });
            s1.Items.Add(new TreeViewItem { Header = "2-1: Generic USB Camera (0bda:5100)  [Video]" });

            var s2 = new TreeViewItem { Header = "192.0.2.51 (Linux USB Host)  •  1.1 ms", IsExpanded = true };
            s2.Items.Add(new TreeViewItem { Header = "1-1: SEMICO USB Keyboard (1a2c:4094)  [HID]" });
            s2.Items.Add(new TreeViewItem { Header = "1-8: SINOWEALTH Wired Gaming Mouse (258a:0029)  [HID]" });
            s2.Items.Add(new TreeViewItem { Header = "2-1: Kingston DataTraveler 3.0 (0951:1666)  [Storage]" });

            nodeHubs.Items.Add(s1);
            nodeHubs.Items.Add(s2);
            nodeHubs.Header = "USB Hubs (2)";
        }

        if (nodeConnected != null)
        {
            nodeConnected.Items.Clear();
            nodeConnected.Items.Add(new TreeViewItem { Header = "1-1: SanDisk Cruzer Blade (0781:5567) -> Virtual Port 1 [CONNECTED]" });
            nodeConnected.Items.Add(new TreeViewItem { Header = "1-8: SINOWEALTH Wired Gaming Mouse (258a:0029) -> Virtual Port 2 [CONNECTED]" });
            nodeConnected.Header = "Connected Devices (2)";
        }

        if (nodeFavorites != null)
        {
            nodeFavorites.Items.Clear();
            nodeFavorites.Items.Add(new TreeViewItem { Header = "SanDisk Cruzer Blade (192.0.2.50 / 1-1) [Auto-Connect]" });
            nodeFavorites.Items.Add(new TreeViewItem { Header = "SINOWEALTH Gaming Mouse (192.0.2.51 / 1-8) [Auto-Connect]" });
            nodeFavorites.Header = "Favorites (2)";
        }

        if (txtLog != null)
        {
            txtLog.Text =
                "[12:10:01] [INFO ] SnakeUSBIP v2.0.0 initialized (WHQL usbip2_ude driver ready)\n" +
                "[12:10:02] [INFO ] Scanning subnet 192.0.2.0/24...\n" +
                "[12:10:03] [INFO ] Found 2 USB/IP server(s):\n" +
                "[12:10:03] [INFO ]   -> 192.0.2.50 (Raspberry Pi 4) [0.7 ms] — 2 device(s)\n" +
                "[12:10:03] [INFO ]   -> 192.0.2.51 (Linux USB Host) [1.1 ms] — 3 device(s)\n" +
                "[12:10:04] [INFO ] Attaching 1-1 SanDisk Cruzer Blade (0781:5567) via TCP 3240...\n" +
                "[12:10:04] [INFO ] Attached to virtual UDE port #1 (WHQL usbip2_ude)\n" +
                "[12:10:05] [INFO ] Attaching 1-8 SINOWEALTH Wired Gaming Mouse (258a:0029)...\n" +
                "[12:10:05] [INFO ] Attached to virtual UDE port #2 (low-latency TCP_NODELAY)\n" +
                "[12:10:06] [INFO ] mTLS 1.3 pairing ready on port 3243";
        }
    }

    private static void RenderWindowToPng(Window window, string outPath, int w, int h)
    {
        window.Measure(new Size(w, h));
        window.Arrange(new Rect(0, 0, w, h));
        window.UpdateLayout();

        var bmp = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
        bmp.Render(window);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bmp));
        using var fs = new FileStream(outPath, FileMode.Create);
        encoder.Save(fs);
    }
}
