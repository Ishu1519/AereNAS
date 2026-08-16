using System;
using System.IO;

namespace AereNASClient
{
    internal class Settings
    {
        private static readonly string ConfigPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "AereNAS", "config.ini");

        public string Ip          { get; set; } = "";
        public int    Port        { get; set; } = 8080;
        public string Username    { get; set; } = "";
        public string Password    { get; set; } = "";
        public string DriveLetter { get; set; } = "Z:";
        public string SyncSource  { get; set; } = "";
        public string SyncDest    { get; set; } = "Z:\\";
        public bool   AutoSync    { get; set; } = true;
        public int    SyncInterval{ get; set; } = 15; // minutes
        public bool   AutoConnect { get; set; } = true;

        public string WebDavUrl => $"http://{Ip}:{Port}";

        public static Settings Load()
        {
            var s = new Settings();
            if (!File.Exists(ConfigPath)) return s;
            foreach (var line in File.ReadAllLines(ConfigPath))
            {
                var parts = line.Split('=', 2);
                if (parts.Length != 2) continue;
                switch (parts[0].Trim())
                {
                    case "ip":           s.Ip           = parts[1].Trim(); break;
                    case "port":         s.Port         = int.TryParse(parts[1].Trim(), out var p) ? p : 8080; break;
                    case "username":     s.Username     = parts[1].Trim(); break;
                    case "password":     s.Password     = parts[1].Trim(); break;
                    case "drive_letter": s.DriveLetter  = parts[1].Trim(); break;
                    case "sync_source":  s.SyncSource   = parts[1].Trim(); break;
                    case "sync_dest":    s.SyncDest     = parts[1].Trim(); break;
                    case "auto_sync":    s.AutoSync     = parts[1].Trim() == "true"; break;
                    case "sync_interval":s.SyncInterval = int.TryParse(parts[1].Trim(), out var si) ? si : 15; break;
                    case "auto_connect": s.AutoConnect  = parts[1].Trim() == "true"; break;
                }
            }
            return s;
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);
            File.WriteAllText(ConfigPath, $@"ip={Ip}
port={Port}
username={Username}
password={Password}
drive_letter={DriveLetter}
sync_source={SyncSource}
sync_dest={SyncDest}
auto_sync={AutoSync.ToString().ToLower()}
sync_interval={SyncInterval}
auto_connect={AutoConnect.ToString().ToLower()}
");
        }
    }
}
