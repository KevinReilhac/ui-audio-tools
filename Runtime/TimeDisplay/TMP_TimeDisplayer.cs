#if TMP_INSTALLED
using TMPro;
using UnityEngine;

namespace UIAudioTools.TimeDisplay
{
    [AddComponentMenu("UI Audio Tools/Time Display/TMP Time Displayer")]
    public class TMP_TimeDisplayer : BaseTimeDisplayer
    {
        [SerializeField] private TextMeshProUGUI text;

        protected override void SetText(string timeText)
        {
            text.text = timeText;
        }
    }
}
#endif