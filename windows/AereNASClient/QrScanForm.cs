using System.Drawing;
using System.Windows.Forms;

namespace AereNASClient
{
    internal class QrScanForm : Form
    {
        public string? ScannedUri { get; private set; }
        private readonly TextBox _manualInput;

        public QrScanForm()
        {
            Text            = "AereNAS — Connect via QR";
            Size            = new Size(420, 220);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            StartPosition   = FormStartPosition.CenterScreen;
            BackColor       = Color.FromArgb(20, 20, 20);
            ForeColor       = Color.White;

            var label = new Label
            {
                Text     = "Paste the aerenas:// URI from QR code, or type manually:",
                Location = new Point(20, 20),
                Size     = new Size(360, 40),
                ForeColor = Color.FromArgb(136, 136, 136)
            };

            _manualInput = new TextBox
            {
                Location  = new Point(20, 70),
                Size      = new Size(360, 30),
                BackColor = Color.FromArgb(30, 30, 30),
                ForeColor = Color.White,
                PlaceholderText = "aerenas://user:password@192.168.x.x:8080",
                Font      = new Font("Consolas", 10)
            };

            var btnOk = new Button
            {
                Text     = "Connect",
                Location = new Point(20, 120),
                Size     = new Size(160, 36),
                BackColor = Color.FromArgb(79, 195, 247),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            btnOk.Click += (_, _) =>
            {
                ScannedUri = _manualInput.Text.Trim();
                DialogResult = DialogResult.OK;
            };

            var btnCancel = new Button
            {
                Text     = "Cancel",
                Location = new Point(200, 120),
                Size     = new Size(160, 36),
                BackColor = Color.FromArgb(40, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { label, _manualInput, btnOk, btnCancel });
        }
    }
}
