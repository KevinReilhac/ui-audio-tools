using UIAudioTools.TimeDisplay;
using UnityEngine;
using UnityEngine.UI;

namespace UIAudioTools.TimeDisplay
{
    [AddComponentMenu("UI Audio Tools/Time Display/Legacy Text Time Displayer")]
    public class LegacyTextTimeDisplayer : BaseTimeDisplayer
    {
        [SerializeField] private Text text;

        protected override void SetText(string timeText)
        {
            text.text = timeText;
        }
    }
}