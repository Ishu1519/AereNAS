using System;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32;

namespace AereNASClient
{
    internal static class DriveMapper
    {
        [DllImport("mpr.dll", CharSet = CharSet.Unicode)]
        private static extern int WNetAddConnection2(ref NETRESOURCE netResource,
            string password, string username, int flags);

        [DllImport("mpr.dll", CharSet = CharSet.Unicode)]
        private static extern int WNetCancelConnection2(string name, int flags, bool force);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct NETRESOURCE
        {
            public int dwScope, dwType, dwDisplayType, dwUsage;
            public string lpLocalName, lpRemoteName, lpComment, lpProvider;
        }

        private const int RESOURCETYPE_DISK = 1;
        private const int CONNECT_UPDATE_PROFILE = 0x00000001;

        public static bool MapDrive(string driveLetter, string url, string username, string password)
        {
            // Ensure WebClient service is configured for HTTP basic auth
            FixWebClientRegistry();
            RestartWebClientService();

            // Disconnect existing mapping if any
            WNetCancelConnection2(driveLetter, 0, true);
            Thread.Sleep(500);

            var netRes = new NETRESOURCE
            {
                dwType      = RESOURCETYPE_DISK,
                lpLocalName = driveLetter,
                lpRemoteName = url
            };

            int result = WNetAddConnection2(ref netRes, password, username, CONNECT_UPDATE_PROFILE);
            return result == 0;
        }

        public static void UnmapDrive(string driveLetter)
        {
            WNetCancelConnection2(driveLetter, 0, true);
        }

        private static void FixWebClientRegistry()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    @"SYSTEM\CurrentControlSet\Services\WebClient\Parameters", true);
                key?.SetValue("BasicAuthLevel", 2, RegistryValueKind.DWord);
            }
            catch { /* needs admin — handled at startup */ }
        }

        private static void RestartWebClientService()
        {
            try
            {
                using var sc = new System.ServiceProcess.ServiceController("WebClient");
                if (sc.Status != System.ServiceProcess.ServiceControllerStatus.Running)
                    sc.Start();
                else
                {
                    sc.Stop();
                    sc.WaitForStatus(System.ServiceProcess.ServiceControllerStatus.Stopped,
                        TimeSpan.FromSeconds(5));
                    sc.Start();
                }
                sc.WaitForStatus(System.ServiceProcess.ServiceControllerStatus.Running,
                    TimeSpan.FromSeconds(10));
            }
            catch { }
        }
    }
}
