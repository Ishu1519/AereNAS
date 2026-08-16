using System;
using System.IO;

namespace AereNASClient
{
    internal class SyncEngine
    {
        private System.Threading.Timer? _timer;
        private readonly Action<string> _log;

        public SyncEngine(Action<string> log) { _log = log; }

        public void Start(Settings settings)
        {
            Stop();
            if (!settings.AutoSync || string.IsNullOrEmpty(settings.SyncSource)) return;
            var interval = TimeSpan.FromMinutes(settings.SyncInterval);
            _timer = new System.Threading.Timer(_ => RunSync(settings), null, TimeSpan.Zero, interval);
        }

        public void Stop() { _timer?.Dispose(); _timer = null; }

        private void RunSync(Settings settings)
        {
            if (!Directory.Exists(settings.SyncSource))
            {
                _log($"[Sync] Source not found: {settings.SyncSource}");
                return;
            }

            // Check drive is accessible
            if (!Directory.Exists(settings.SyncDest))
            {
                _log("[Sync] Drive not accessible, skipping");
                return;
            }

            _log("[Sync] Starting move sync...");
            int moved = 0, failed = 0;

            foreach (var file in Directory.GetFiles(settings.SyncSource, "*", SearchOption.AllDirectories))
            {
                try
                {
                    var relative = Path.GetRelativePath(settings.SyncSource, file);
                    var dest     = Path.Combine(settings.SyncDest, relative);
                    var destDir  = Path.GetDirectoryName(dest)!;

                    Directory.CreateDirectory(destDir);

                    // Copy then verify, then delete source (safer than Move across network)
                    File.Copy(file, dest, overwrite: true);
                    var srcInfo  = new FileInfo(file);
                    var destInfo = new FileInfo(dest);

                    if (destInfo.Length == srcInfo.Length)
                    {
                        File.Delete(file);
                        moved++;
                        _log($"[Sync] Moved: {relative}");
                    }
                    else
                    {
                        failed++;
                        _log($"[Sync] Verify failed, kept: {relative}");
                    }
                }
                catch (Exception ex)
                {
                    failed++;
                    _log($"[Sync] Error on {Path.GetFileName(file)}: {ex.Message}");
                }
            }

            _log($"[Sync] Done. Moved: {moved}, Failed: {failed}");
        }
    }
}
