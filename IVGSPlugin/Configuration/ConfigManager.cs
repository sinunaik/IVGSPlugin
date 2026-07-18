using System;
using System.IO;
using Newtonsoft.Json;

namespace IVGSPlugin.Configuration
{
    internal static class ConfigManager
    {
        private static readonly string ConfigFile =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                         "Config",
                         "Config.json");

        public static PluginConfig Load()
        {
            if (!File.Exists(ConfigFile))
            {
                throw new FileNotFoundException(
                    "Configuration file not found.",
                    ConfigFile);
            }

            string json = File.ReadAllText(ConfigFile);

            PluginConfig config =
                JsonConvert.DeserializeObject<PluginConfig>(json);

            if (config == null)
            {
                throw new Exception("Invalid configuration.");
            }

            Validate(config);

            return config;
        }

        private static void Validate(PluginConfig config)
        {
            if (string.IsNullOrWhiteSpace(config.PipeName))
                throw new Exception("PipeName cannot be empty.");

            if (config.ConnectionTimeout <= 0)
                throw new Exception("Invalid ConnectionTimeout.");

            if (string.IsNullOrWhiteSpace(config.Mode))
                throw new Exception("Mode cannot be empty.");
        }
    }
}