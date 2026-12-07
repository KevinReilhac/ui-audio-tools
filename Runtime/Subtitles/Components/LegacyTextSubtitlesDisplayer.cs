using UnityEngine;
using UnityEngine.UI;

namespace UIAudioTools.Subtitles
{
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