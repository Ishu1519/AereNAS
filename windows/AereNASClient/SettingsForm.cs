using System.Drawing;
using System.Windows.Forms;

namespace AereNASClient
{
    internal class SettingsForm : Form
    {
        public Settings UpdatedSettings { get; private set; }
        private readonly TextBox _tbIp, _tbPort, _tbUser, _tbPass, _tbDrive, _tbSyncSrc, _tbSyncDest, _tbInterval;
        private readonly CheckBox _cbAutoSync, _cbAutoConnect;

        public SettingsForm(Settings current)
        {
            UpdatedSettings = current;
            Text            = "AereNAS Settings";
            Size            = new Size(460, 480);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = Color.FromArgb(20, 20, 20);
            ForeColor       = Color.White;

            int y = 20;
            Label Lbl(string t) => new Label { Text = t, Location = new Point(20, y), Size = new Size(120, 24), ForeColor = Color.FromArgb(136,136,136) };
            TextBox Tb(string val) { var t = new TextBox { Location = new Point(150, y), Size = new Size(280, 24), Text = val, BackColor = Color.FromArgb(30,30,30), ForeColor = Color.White }; y += 32; return t; }

            Controls.Add(Lbl("Phone IP")); _tbIp       = Tb(current.Ip);       Controls.Add(_tbIp);
            Controls.Add(Lbl("Port"));    _tbPort      = Tb(current.Port.ToString()); Controls.Add(_tbPort);
            Controls.Add(Lbl("Username"));_tbUser      = Tb(current.Username); Controls.Add(_tbUser);
            Controls.Add(Lbl("Password"));_tbPass      = Tb(current.Password); Controls.Add(_tbPass);
            Controls.Add(Lbl("Drive Letter")); _tbDrive = Tb(current.DriveLetter); Controls.Add(_tbDrive);
            Controls.Add(Lbl("Sync Source")); _tbSyncSrc = Tb(current.SyncSource); Controls.Add(_tbSyncSrc);
            Controls.Add(Lbl("Sync Dest")); _tbSyncDest = Tb(current.SyncDest); Controls.Add(_tbSyncDest);
            Controls.Add(Lbl("Interval (min)")); _tbInterval = Tb(current.SyncInterval.ToString()); Controls.Add(_tbInterval);

            _cbAutoSync = new CheckBox { Text = "Auto-sync", Location = new Point(20, y), Checked = current.AutoSync, ForeColor = Color.White }; y += 30;
            _cbAutoConnect = new CheckBox { Text = "Auto-connect on start", Location = new Point(20, y), Checked = current.AutoConnect, ForeColor = Color.White }; y += 40;
            Controls.Add(_cbAutoSync); Controls.Add(_cbAutoConnect);

            var btnSave = new Button { Text = "Save", Location = new Point(20, y), Size = new Size(200, 36), BackColor = Color.FromArgb(79,195,247), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat };
            btnSave.Click += (_, _) =>
            {
                UpdatedSettings = new Settings
                {
                    Ip           = _tbIp.Text.Trim(),
                    Port         = int.TryParse(_tbPort.Text, out var p) ? p : 8080,
                    Username     = _tbUser.Text.Trim(),
                    Password     = _tbPass.Text.Trim(),
                    DriveLetter  = _tbDrive.Text.Trim(),
                    SyncSource   = _tbSyncSrc.Text.Trim(),
                    SyncDest     = _tbSyncDest.Text.Trim(),
                    SyncInterval = int.TryParse(_tbInterval.Text, out var si) ? si : 15,
                    AutoSync     = _cbAutoSync.Checked,
                    AutoConnect  = _cbAutoConnect.Checked
                };
                DialogResult = DialogResult.OK;
            };
            Controls.Add(btnSave);
        }
    }
}
