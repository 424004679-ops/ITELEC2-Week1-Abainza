
using System;
using System.IO;

namespace Week3_Prototype
{
    internal static class AppLogger
    {
        private static readonly string LogFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Week3_Prototype",
            "Logs"
        );

        private static string LogFile =>
            Path.Combine(LogFolder, "application.log");

        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(LogFolder);

                string logEntry =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
                    $"{level} | " +
                    $"Version: {ApplicationVersion()} | " +
                    $"{message}{Environment.NewLine}";

                File.AppendAllText(LogFile, logEntry);
            }
            catch (UnauthorizedAccessException)
            {
                // Logging must not interrupt the application.
            }
            catch (IOException)
            {
                // Logging must not interrupt the application.
            }
        }

        private static string ApplicationVersion()
        {
            return System.Windows.Forms.Application.ProductVersion;
        }
    }
}
