using System.Threading;
using IVGSPlugin.Communication;
using IVGSPlugin.Configuration;
using IVGSPlugin.Core;

namespace IVGSPlugin
{
    public static class IVGS
    {
        private static PipeClient _pipe;
        private static IVGSLauncher _launcher;
        private static PluginConfig _config;

        public static bool Initialize()
        {
            // Load configuration
            _config = ConfigManager.Load();

            // Create launcher
            _launcher = new IVGSLauncher();

            // Launch backend if enabled
            if (_config.AutoLaunch)
            {
                if (!_launcher.Launch(_config.IVGSExePath))
                    return false;

                Thread.Sleep(2000);
            }

            // Connect to Named Pipe
            _pipe = new PipeClient(_config.PipeName);

            return _pipe.Connect(_config.ConnectionTimeout);
        }

        public static bool Speak(int index)
        {
            string response = _pipe.SendCommand($"SPEAK|{index}");

            return response == "OK";
        }

        public static bool Stop()
        {
            string response = _pipe.SendCommand("STOP");

            return response == "OK";
        }

        public static void Close()
        {
            if (_pipe != null)
            {
                _pipe.Disconnect();
            }
        }
    }
}