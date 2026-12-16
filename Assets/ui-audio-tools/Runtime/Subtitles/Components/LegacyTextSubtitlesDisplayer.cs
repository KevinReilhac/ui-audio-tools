using UnityEngine;
using UnityEngine.UI;

namespace UIAudioTools.Subtitles
{
    [AddComponentMenu("UI Audio Tools/Subtitles/Legacy Text Subtitles Displayer")]
    public class LegacyTextSubtitlesDisplayer : baseSubtitlesDisplayer
    {
        [Header("References")]
        [SerializeField] private Text text;

        protected override void SetText(string textLine)
        {
            text.text = textLine;
        }
    }
}