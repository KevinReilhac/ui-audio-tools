#if TMP_INSTALLED
using TMPro;
using UnityEngine;

namespace UIAudioTools.Subtitles
{
    public class TMP_SubtitlesDisplayer : baseSubtitlesDisplayer
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI text;

        protected override void SetText(string textLine)
        {
            text.text = textLine;
        }
    }
}
#endif