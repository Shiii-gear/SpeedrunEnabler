using SpeedrunEnabler.Runtime;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SpeedrunEnabler.Runtime.Extras
{
    public class SpeedrunEnablerTimerUI : MonoBehaviour
    {
        public Text UnityText;
        public TextMeshProUGUI TMPText;
        void Update()
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(SpeedrunEnabler.InternalGameTime);
            string formattedTime = timeSpan.ToString(@"hh\:mm\:ss\.fff");
            if (UnityText != null) UnityText.text = formattedTime;
            if (TMPText != null) TMPText.text = formattedTime;
        }
    }
}
