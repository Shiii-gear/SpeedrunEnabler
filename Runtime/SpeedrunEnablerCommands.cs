using UnityEngine;

namespace SpeedrunEnabler.Runtime
{
    [CreateAssetMenu(fileName = "SpeedrunEnablerCommands", menuName = "Scriptable Objects/SpeedrunEnablerCommands")]
    public class SpeedrunEnablerCommands : ScriptableObject
    {
        public void SendCommand(string command)
        {
            SpeedrunEnabler.SendCommand(command);
        }
        public void SetSpeedrunTimer(float timeInSeconds)
        {
            SpeedrunEnabler.SetSpeedrunTimer(timeInSeconds);
        }
        public void StartOrResumeSpeedrunTimer()
        {
            SpeedrunEnabler.StartOrResumeSpeedrunTimer();
        }
        public void PauseSpeedrunTimer()
        {
            SpeedrunEnabler.PauseSpeedrunTimer();
        }
    }
}
