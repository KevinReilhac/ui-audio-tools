using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UIAudioTools.Controlls
{
    /// <summary>
    /// Show and controll the progress of your audiofile
    /// </summary>
    [AddComponentMenu("UI Audio Tools/Controlls/Audio Progress Slider", 10)]
    public class AudioProgressSlider : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Slider slider;

        private bool wasPlayingBeforeManipulate = false;
        private bool wasManipulate = false;

        private void OnEnable()
        {
            if (slider == null)
            {
                Debug.LogError("AudioProgressSlider: Slider is required.");
                return;
            }
            if (audioSource == null)
            {
                Debug.LogError("AudioProgressSlider: AudioSource is required.");
                return;
            }

            slider.minValue = 0;
            slider.maxValue = 1;
            slider.onValueChanged.AddListener(OnSliderValueChanged);
            wasPlayingBeforeManipulate = audioSource.isPlaying;
        }

        private void OnDisable()
        {
            if (slider != null)
                slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }

        private void OnSliderValueChanged(float value)
        {
            value = Mathf.Clamp01(value);
            if (audioSource.clip != null && audioSource.clip.length > 0)
                audioSource.time = audioSource.clip.length * value;

            // If the audio source is stopped, we need to play and pause it to update the time correctly
            if (IsStopped())
            {
                audioSource.Play();
                audioSource.Pause();
            }
        }

        private void Update()
        {
            if (IsSliderBeingDragged(slider))
            {
                if (wasManipulate == false)
                {
                    wasPlayingBeforeManipulate = audioSource.isPlaying;
                    if (wasPlayingBeforeManipulate)
                        audioSource.Pause();
                    wasManipulate = true;
                }
                return;
            }

            if (wasManipulate)
            {
                if (wasPlayingBeforeManipulate)
                    audioSource.Play();
                else
                    audioSource.Pause();
            }

            wasManipulate = false;
            wasPlayingBeforeManipulate = audioSource.isPlaying;
            if (audioSource.clip != null && audioSource.clip.length > 0)
                slider.SetValueWithoutNotify(audioSource.time / audioSource.clip.length);
            else
                slider.SetValueWithoutNotify(0);
        }

        public bool IsSliderBeingDragged(Slider slider)
        {
            return slider.IsActive() &&
                   EventSystem.current != null &&
                   EventSystem.current.currentSelectedGameObject == slider.gameObject &&
                   Input.GetMouseButton(0);
        }

        private bool IsStopped()
        {
            return !audioSource.isPlaying && audioSource.time == 0;
        }
    }
}