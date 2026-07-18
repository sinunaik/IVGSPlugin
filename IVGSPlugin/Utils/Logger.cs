using System;

namespace IVGSPlugin.Utils
{
    internal static class Logger
    {
        public static void Log(string message)
        {
            Console.WriteLine("[IVGS] " + message);
        }
    }
}