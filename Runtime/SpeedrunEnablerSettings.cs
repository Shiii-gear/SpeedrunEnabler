using UnityEngine;

namespace SpeedrunEnabler.Runtime
{
    public class SpeedrunEnablerSettings : ScriptableObject
    {
        public bool UseCustomGameTime = true;

        [Header("LiveSplit integration")]
        public bool UseLiveSplit = true;
        public string LiveSplitIP = "127.0.0.1";
        public int LiveSplitPort = 16834;

        [Header("LogFile integration")]
        public bool UseLogFile = true;
    }
}
