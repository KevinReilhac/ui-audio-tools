using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UIAudioTools.Controlls
{
    [AddComponentMenu("UI Audio Tools/Controlls/Play Pause Icon", 10)]
    public class PlayPauseIcon : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image icon;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Sprite OnPlayingIcon;
        [SerializeField] private Sprite OnPausedIcon;

        private bool lastIsPlaying = false;

        private void Awake()
        {
            if (audioSource == null)
            {
                Debug.LogError("PlayPauseIcon: AudioSource is required.");
                enabled = false;
                return;
            }
            if (icon == null)
            {
                Debug.LogError("PlayPauseIcon: Image icon reference is required.");
                enabled = false;
                return;
            }
        }

        private void OnEnable()
        {
            if (audioSource == null)
                return;

            lastIsPlaying = audioSource.isPlaying;
            UpdateIcon(lastIsPlaying);
        }

        private void Update()
        {
            if (audioSource.isPlaying != lastIsPlaying)
            {
                lastIsPlaying = audioSource.isPlaying;
                UpdateIcon(lastIsPlaying);
            }
        }

        private void UpdateIcon(bool isPlaying)
        {
            icon.sprite = isPlaying ? OnPlayingIcon : OnPausedIcon;
        }
    }
}