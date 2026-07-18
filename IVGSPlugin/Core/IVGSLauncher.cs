using System;
using System.Diagnostics;
using System.IO;

namespace IVGSPlugin.Core
{
    internal class IVGSLauncher
    {
        private Process _process;

        public bool IsRunning()
        {
            return Process.GetProcessesByName("IVGS").Length > 0;
        }

        public bool Launch(string exePath)
        {
            if (IsRunning())
                return true;

            if (!File.Exists(exePath))
                throw new FileNotFoundException("IVGS.exe not found.", exePath);

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = exePath,
                UseShellExecute = true,
                WorkingDirectory = Path.GetDirectoryName(exePath)
            };

            _process = Process.Start(startInfo);

            return _process != null;
        }

        public void Close()
        {
            if (_process != null && !_process.HasExited)
            {
                _process.Kill();
                _process.Dispose();
            }
        }
    }
}