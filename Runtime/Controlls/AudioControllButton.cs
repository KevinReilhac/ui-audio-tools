using UnityEngine;
using UnityEngine.UI;

namespace UIAudioTools.Controlls
{
    /// <summary>
    /// A UI button component that controls an AudioSource playback state.
    /// Supports play, pause, toggle, rewind, and stop actions.
    /// </summary>
    [AddComponentMenu("UI Audio Tools/Controlls/Audio Controll Button", 10)]
    public class AudioControllButton : MonoBehaviour
    {
        private enum EMode
        {
            PlayPauseToggle,
            Play,
            Pause,
            Rewind,
            Stop
        }

        [Header("References")]
        [SerializeField] private Button button;
        [SerializeField] private AudioSource audioSource;
        [Header("Settings")]
        [Tooltip("Defines the audio action performed when the button is clicked")]
        [SerializeField] private EMode mode;

        private void OnEnable()
        {
            if (button == null)
            {
                Debug.LogError("AudioButton: button field is required.", this);
                return;
            }
            if (audioSource == null)
            {
                Debug.LogError("AudioButton: audioSource field is required.", this);
                return;
            }

            button.onClick.AddListener(OnButtonClicked);
        }


        private void OnDisable()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnButtonClicked);
            }
        }

        private void OnButtonClicked()
        {
            switch (mode)
            {
                case EMode.PlayPauseToggle:
                    ToggleHandler();
                    break;
                case EMode.Play:
                    PlayHandler();
                    break;
                case EMode.Pause:
                    PauseHandler();
                    break;
                case EMode.Stop:
                    StopHandler();
                    break;
                case EMode.Rewind:
                    RewindHandler();
                    break;
            }
        }

        private void RewindHandler()
        {
            audioSource.time = 0;
        }

        private void StopHandler()
        {
            audioSource.Pause();
            audioSource.time = 0;
        }

        private void PauseHandler()
        {
            audioSource.Pause();
        }

        private void PlayHandler()
        {
            audioSource.Play();
        }

        private void ToggleHandler()
        {
            if (audioSource.isPlaying)
                audioSource.Pause();
            else
                audioSource.Play();
        }
    }
}