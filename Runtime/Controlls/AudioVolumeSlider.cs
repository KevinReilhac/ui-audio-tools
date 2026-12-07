using System;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UIAudioTools.Controlls
{
    [AddComponentMenu("UI Audio Tools/Controlls/Audio Volume slider", 10)]
    public class AudioVolumeSlider : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Slider slider;
        [SerializeField] [Range(0, 1)] private float defaultValue = 1f;
        [Header("Volume Icon (Optional)")]
        [SerializeField] private Image volumeIcon;
        [SerializeField] private Sprite volumeOnIcon;
        [SerializeField] private Sprite volumeOffIcon;
        [SerializeField] private bool muteOnClickVolumeIcon = false;
        [Header("Settings")]
        [Tooltip("Save slider value in PlayerSettings (save is based on scene name and gameobject name)")]
        [SerializeField] private bool saveVolumeSliderValue = false;

        private string key = null;
        private float lastUnmutedValue = 0f;
        private Button muteUnmuteButton = null;

        private void OnEnable()
        {
            if (slider == null)
            {
                Debug.LogError("AudioVolumeSlider: Slider is required.");
                return;
            }
            if (audioSource == null)
            {
                Debug.LogError("AudioVolumeSlider: AudioSource is required.");
                return;
            }

            if (volumeIcon != null)
                SetupVolumeIcon();
            SetupSlider();
        }

        private void OnDisable()
        {
            if (slider != null)
                slider.onValueChanged.RemoveListener(OnSliderValueChanged);
            if (muteUnmuteButton != null)
                muteUnmuteButton.onClick.RemoveListener(OnMuteUnmuteClicked);
        }

        private void SetupVolumeIcon()
        {
            if (muteOnClickVolumeIcon)
            {
                if (muteUnmuteButton == null)
                {
                    muteUnmuteButton = volumeIcon.GetComponent<Button>();
                    if (muteUnmuteButton == null)
                        muteUnmuteButton = volumeIcon.gameObject.AddComponent<Button>();
                    muteUnmuteButton.onClick.AddListener(OnMuteUnmuteClicked);
                }
            }
        }

        private void SetupSlider()
        {
            slider.minValue = 0;
            slider.maxValue = 1;
            slider.onValueChanged.AddListener(OnSliderValueChanged);
            slider.value = GetSavedValue();
        }

        private void OnMuteUnmuteClicked()
        {
            if (slider.value > 0)
            {
                lastUnmutedValue = slider.value;
                slider.value = 0;
            }
            else
            {
                slider.value = lastUnmutedValue;
            }
        }

        private void OnSliderValueChanged(float value)
        {
            if (saveVolumeSliderValue)
                SetSavedValue(value);
            audioSource.volume = value;

            UpdateVolumeIcon(value == 0);
        }

        private void UpdateVolumeIcon(bool isMuted)
        {
            if (volumeIcon != null)
                volumeIcon.sprite = isMuted ? volumeOffIcon : volumeOnIcon;
        }

        private string GetUniqueKey()
        {
            if (key == null)
            {
                StringBuilder keyBuilder = new StringBuilder();

                keyBuilder.Append("AudioVolumeBar[");
                keyBuilder.Append(SceneManager.GetActiveScene().name);
                keyBuilder.Append("/");
                keyBuilder.Append("name");
                keyBuilder.Append("]");

                key = keyBuilder.ToString();
            }

            return key;
        }

        private float GetSavedValue()
        {
            return PlayerPrefs.GetFloat(GetUniqueKey(), defaultValue);
        }

        private void SetSavedValue(float value)
        {
            PlayerPrefs.SetFloat(GetUniqueKey(), value);
        }
    }
}