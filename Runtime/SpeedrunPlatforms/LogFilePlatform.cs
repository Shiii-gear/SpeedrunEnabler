using System.IO;
using UnityEngine;

namespace SpeedrunEnabler.Runtime
{
    public class LogFilePlatform : ISpeedrunPlatform
    {
        private string _filePath;
        public void Initialize(SpeedrunEnablerSettings settings)
        {
            _filePath = Path.Combine(Application.persistentDataPath, "speedrun_log.txt");
            File.WriteAllText(_filePath, "--- SPEEDRUN LOG STARTED ---\n"); // Reset log file
        }

        public void SendCommand(string command)
        {
            AppendToLog($"COMMAND : {command.ToUpper()}");
        }

        public void Shutdown()
        {
            AppendToLog("--- SPEEDRUN LOG CLOSED ---");
        }

        public void SyncIngameTime(double seconds)
        {
            // No time log
        }

        private void AppendToLog(string message)
        {
            System.TimeSpan timeSpan = System.TimeSpan.FromSeconds(SpeedrunEnabler.InternalGameTime);
            string formattedTime = timeSpan.ToString(@"hh\:mm\:ss\.fff");

            File.AppendAllText(_filePath, $"[{formattedTime}] {message}\n");
        }
    }
}
