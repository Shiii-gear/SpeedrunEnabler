using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;

namespace SpeedrunEnabler.Runtime
{
    public static class SpeedrunEnabler
    {
        private static bool _isInitialized = false;
        private static SpeedrunEnablerSettings settings;

        public static double InternalGameTime { get; private set; }
        private static bool _isGameRunning = true;

        private static List<ISpeedrunPlatform> _platforms = new List<ISpeedrunPlatform>();


        public static void SendCommand(string command)
        {
            foreach (ISpeedrunPlatform platform in _platforms) platform.SendCommand(command);
        }
        public static void SetSpeedrunTimer(float timeInSeconds)
        {
            if (!settings.UseCustomGameTime)
            {
                Debug.LogWarning("SetSpeedrunTimer called but UseCustomGameTime is disabled in settings. Ignoring.");
                return;
            }

            InternalGameTime = timeInSeconds;
            foreach (ISpeedrunPlatform platform in _platforms) platform.SyncIngameTime(InternalGameTime);
        }
        public static void StartOrResumeSpeedrunTimer()
        {
            if (!settings.UseCustomGameTime)
            {
                Debug.LogWarning("SetSpeedrunTimer called but UseCustomGameTime is disabled in settings. Ignoring.");
                return;
            }

            _isGameRunning = true;
        }
        public static void PauseSpeedrunTimer()
        {
            if (!settings.UseCustomGameTime)
            {
                Debug.LogWarning("SetSpeedrunTimer called but UseCustomGameTime is disabled in settings. Ignoring.");
                return;
            }

            _isGameRunning = false;
        }


        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;

            settings = Resources.Load<SpeedrunEnablerSettings>("SpeedrunEnablerSettings");
            if (settings == null)
            {
                Debug.LogError("SpeedrunEnablerSettings asset not found in Resources folder. Going with default settings.");
                settings = ScriptableObject.CreateInstance<SpeedrunEnablerSettings>();
            }

            _platforms = new List<ISpeedrunPlatform>();
            if (settings.UseLiveSplit) _platforms.Add(new LiveSplitPlatform());
            if (settings.UseLogFile) _platforms.Add(new LogFilePlatform());

            if (settings.UseCustomGameTime) InjectIntoPlayerLoop();

            foreach (ISpeedrunPlatform platform in _platforms) platform.Initialize(settings);

            Application.quitting += () => { foreach (ISpeedrunPlatform platform in _platforms) platform.Shutdown(); };
        }
        private static void InjectIntoPlayerLoop()
        {
            PlayerLoopSystem playerLoop = PlayerLoop.GetCurrentPlayerLoop();

            PlayerLoopSystem customUpdateSystem = new PlayerLoopSystem()
            {
                type = typeof(SpeedrunEnabler),
                updateDelegate = SpeedrunEnablerUpdate
            };

            for (int i = 0; i < playerLoop.subSystemList.Length; i++)
            {
                if (playerLoop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.Update))
                {
                    var updateSystem = playerLoop.subSystemList[i];
                    var newSubSystems = new PlayerLoopSystem[updateSystem.subSystemList.Length + 1];
                    updateSystem.subSystemList.CopyTo(newSubSystems, 0);
                    newSubSystems[^1] = customUpdateSystem;
                    playerLoop.subSystemList[i].subSystemList = newSubSystems;
                    break;
                }
            }
            PlayerLoop.SetPlayerLoop(playerLoop);
        }
        private static void SpeedrunEnablerUpdate()
        {
            if (!_isGameRunning) return;

            InternalGameTime += Time.unscaledDeltaTime;
            foreach (ISpeedrunPlatform platform in _platforms) platform.SyncIngameTime(InternalGameTime);
        }
    }
}