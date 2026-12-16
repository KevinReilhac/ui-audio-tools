using UnityEngine;
using System;
using System.Collections;

namespace UIAudioTools.TimeDisplay
{
    public abstract class BaseTimeDisplayer : MonoBehaviour
    {
        private enum EDisplayMode
        {
            CurrentTime,
            RemainingTime,
            Progress
        }
        [Header("Settings")]
        [Tooltip("Current time : display the current time of the audio source\nRemaining time : display the remaining time of the audio source\nProgress : display the current time and the total length of the audio source")]
        [SerializeField] private EDisplayMode displayMode = EDisplayMode.CurrentTime;
        [SerializeField] private string timeFormat = @"mm\:ss";
        [Tooltip("Refresh rate : if <= 0 -> every frame\n if refreshrate = 60 -> 60 times per seconds")]
        [SerializeField] private float refreshRate = 20;
        [Header("References")]
        [SerializeField] private AudioSource audioSource;

        private Coroutine coroutine;

        private void OnEnable()
        {
            coroutine = StartCoroutine(UpdateCoroutine());
        }

        private IEnumerator UpdateCoroutine()
        {
            while (enabled)
            {
                UpdateText();
                if (refreshRate > 0)
                    yield return new WaitForSeconds(1 / refreshRate);
                else
                    yield return new WaitForEndOfFrame();
            }
        }

        private void OnDisable()
        {
            if (coroutine != null)
                StopCoroutine(coroutine);
        }

        private string GetTimeString(float seconds)
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
            return timeSpan.ToString(timeFormat);
        }

        private string GetCurrentTimeString()
        {
            return GetTimeString(audioSource.time);
        }

        private string GetRemainingTimeString()
        {
            if (audioSource.clip == null)
                return GetTimeString(0);

            return string.Format("-{0}", GetTimeString(audioSource.clip.length - audioSource.time));
        }

        private string GetProgressTimeString()
        {
            float clipLenght = audioSource.clip != null ? audioSource.clip.length : 0f;

            return string.Format("{0} / {1}", GetTimeString(audioSource.time), GetTimeString(clipLenght));
        }

        private string GetNewTimeString()
        {
            return displayMode switch
            {
                EDisplayMode.CurrentTime => GetCurrentTimeString(),
                EDisplayMode.RemainingTime => GetRemainingTimeString(),
                EDisplayMode.Progress => GetProgressTimeString(),
                _ => GetCurrentTimeString()
            };
        }

        private void UpdateText()
        {
            SetText(GetNewTimeString());
        }

        protected abstract void SetText(string text);
    }
}