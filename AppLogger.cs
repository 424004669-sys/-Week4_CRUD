
using System;
using System.IO;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public static class AppLogger
    {
        public static string FolderPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData),
            "LunaStudentManagement");

        public static string LogPath =
            Path.Combine(FolderPath, "app.log");

        public static void Log(string level, string message)
        {
            try
            {
                Directory.CreateDirectory(FolderPath);

                message = message.Replace("\r", " ")
                                 .Replace("\n", " ");

                string entry =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | " +
                    $"{level} | " +
                    $"v{Application.ProductVersion} | " +
                    $"{message}";

                File.AppendAllText(
                    LogPath, entry + Environment.NewLine);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Unable to access the log folder.");
            }
            catch (IOException)
            {
                MessageBox.Show("Unable to write the log file.");
            }
        }
    }
}
