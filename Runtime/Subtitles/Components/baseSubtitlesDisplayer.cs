using System;
using System.Collections;
using UIAudioTools.Subtitles;
using UnityEngine;

namespace UIAudioTools.Subtitles
{
    public abstract class baseSubtitlesDisplayer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ASubtitles subtitles;
        [SerializeField] private AudioSource audioSource;
        [Tooltip("Refresh rate : if <= 0 -> every frame\n if refreshrate = 60 -> 60 times per seconds")]
        [SerializeField] private float refreshRate = 20;

        private Coroutine coroutine;

        private void OnEnable()
        {
            coroutine = StartCoroutine(UpdateCoroutine());
        }

        private IEnumerator UpdateCoroutine()
        {
            while (enabled)
            {
                SetText(subtitles.GetLineByTime(audioSource.time));
                if (refreshRate > 0)
                    yield return new WaitForSeconds(refreshRate / 60);
                else
                    yield return new WaitForEndOfFrame();
            }
        }

        private void OnDisable()
        {
            StopCoroutine(coroutine);
        }

        abstract protected void SetText(string textLine);
    }
}