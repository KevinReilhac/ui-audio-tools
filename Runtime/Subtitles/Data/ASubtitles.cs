
using UnityEngine;

namespace UIAudioTools.Subtitles
{
    public abstract class ASubtitles : ScriptableObject
    {
        public abstract string GetLineByTime(float time);
    }
}