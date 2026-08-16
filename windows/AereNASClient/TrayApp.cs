using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AereNASClient
{
    internal class TrayApp : ApplicationContext
    {
        private NotifyIcon   _tray     = null!;
        private Settings     _settings = null!;
        private SyncEngine   _sync     = null!;
        private bool         _connected = false;
        private System.Threading.Timer? _reconnectTimer;

        public TrayApp()
        {
            _settings = Settings.Load();
            _sync     = new SyncEngine(Log);

            BuildTray();

            if (_settings.AutoConnect && !string.IsNullOrEmpty(_settings.Ip))
                Task.Run(Connect);

            // Reconnect check every 60s
            _reconnectTimer = new System.Threading.Timer(_ =>
            {
                if (_settings.AutoConnect && !string.IsNullOrEmpty(_settings.Ip) && !_connected)
                    Task.Run(Connect);
            }, null, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1));
        }

        private void BuildTray()
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("AereNAS", null).Enabled = false;
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Connect",      null, (_, _) => Task.Run(Connect));
            menu.Items.Add("Disconnect",   null, (_, _) => Disconnect());
            menu.Items.Add("Sync Now",     null, (_, _) => Task.Run(() => _sync.Start(_settings)));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Scan QR Code", null, (_, _) => ScanQr());
            menu.Items.Add("Settings",     null, (_, _) => OpenSettings());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit",         null, (_, _) => ExitApp());

            _tray = new NotifyIcon
            {
                Icon             = SystemIcons.Application,
                Text             = "AereNAS — Disconnected",
                Visible          = true,
                ContextMenuStrip = menu
            };
        }

        private async Task Connect()
        {
            SetTrayText("AereNAS — Connecting…");
            Log($"Connecting to {_settings.WebDavUrl}...");

            bool ok = DriveMapper.MapDrive(
                _settings.DriveLetter,
                _settings.WebDavUrl,
                _settings.Username,
                _settings.Password);

            _connected = ok;
            if (ok)
            {
                SetTrayText($"AereNAS — {_settings.DriveLetter} Connected");
                Log($"Drive {_settings.DriveLetter} mapped successfully");
                _tray.ShowBalloonTip(3000, "AereNAS", $"Drive {_settings.DriveLetter} connected", ToolTipIcon.Info);
                if (_settings.AutoSync) _sync.Start(_settings);
            }
            else
            {
                SetTrayText("AereNAS — Connection Failed");
                Log("Drive mapping failed — check phone IP and server status");
                _tray.ShowBalloonTip(3000, "AereNAS", "Connection failed. Check phone.", ToolTipIcon.Warning);
            }
        }

        private void Disconnect()
        {
            _sync.Stop();
            DriveMapper.UnmapDrive(_settings.DriveLetter);
            _connected = false;
            SetTrayText("AereNAS — Disconnected");
            Log("Disconnected");
        }

        private void ScanQr()
        {
            // Open webcam capture dialog to scan QR
            using var form = new QrScanForm();
            if (form.ShowDialog() == DialogResult.OK && form.ScannedUri != null)
            {
                ParseAndApplyUri(form.ScannedUri);
                _settings.Save();
                Task.Run(Connect);
            }
        }

        private void ParseAndApplyUri(string uri)
        {
            // Format: aerenas://user:password@ip:port
            var match = Regex.Match(uri, @"aerenas://(.+):(.+)@(.+):(\d+)");
            if (match.Success)
            {
                _settings.Username = match.Groups[1].Value;
                _settings.Password = match.Groups[2].Value;
                _settings.Ip       = match.Groups[3].Value;
                _settings.Port     = int.Parse(match.Groups[4].Value);
                Log($"QR parsed: {_settings.Ip}:{_settings.Port} user={_settings.Username}");
            }
        }

        private void OpenSettings()
        {
            using var form = new SettingsForm(_settings);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _settings = form.UpdatedSettings;
                _settings.Save();
                Disconnect();
                Task.Run(Connect);
            }
        }

        private void ExitApp()
        {
            Disconnect();
            _reconnectTimer?.Dispose();
            _tray.Visible = false;
            Application.Exit();
        }

        private void SetTrayText(string text)
        {
            var truncated = text[..Math.Min(text.Length, 63)];
            if (_tray.ContextMenuStrip?.InvokeRequired == true)
                _tray.ContextMenuStrip.Invoke((Action)(() => _tray.Text = truncated));
            else
                _tray.Text = truncated;
        }

        private void Log(string msg) =>
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {msg}");
    }
}
