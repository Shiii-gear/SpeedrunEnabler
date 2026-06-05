using UnityEngine;

namespace SpeedrunEnabler.Runtime
{
    [CreateAssetMenu(fileName = "SpeedrunEnablerSettings", menuName = "Scriptable Objects/SpeedrunEnablerSettings")]
    public class SpeedrunEnablerSettings : ScriptableObject
    {
        public bool UseCustomGameTime = false;
    }
}
