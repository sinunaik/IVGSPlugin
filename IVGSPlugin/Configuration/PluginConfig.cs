namespace IVGSPlugin.Configuration
{
    public class PluginConfig
    {
        public string Version { get; set; }

        public string Mode { get; set; }

        public string IVGSExePath { get; set; }

        public string PythonExePath { get; set; }

        public string BackendScript { get; set; }

        public string PipeName { get; set; }

        public bool AutoLaunch { get; set; }

        public int ConnectionTimeout { get; set; }

        public bool LogEnabled { get; set; }

        public string LogPath { get; set; }
    }
}