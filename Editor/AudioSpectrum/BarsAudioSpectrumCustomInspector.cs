
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;

namespace UIAudioTools.AudioSpectrum.Editors
{
    [CustomEditor(typeof(BarsAudioSpectrum))]
    public class BarsAudioSpectrumCustomEditor : Editor
    {
        private BarsAudioSpectrum barsAudioSpectrum;
        private SerializedProperty barsCountPropertyField;

        private void OnEnable()
        {
            barsAudioSpectrum = target as BarsAudioSpectrum;
            barsCountPropertyField = serializedObject.FindProperty("barsCount");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (barsCountPropertyField.intValue < 64)
            {
                barsCountPropertyField.intValue = 64;
                serializedObject.ApplyModifiedProperties();
            }
            if (barsCountPropertyField.intValue > 8192)
            {
                barsCountPropertyField.intValue = 8192;
                serializedObject.ApplyModifiedProperties();
            }
            if (!Mathf.IsPowerOfTwo(barsCountPropertyField.intValue))
            {
                barsCountPropertyField.intValue = Mathf.NextPowerOfTwo(barsCountPropertyField.intValue);
                serializedObject.ApplyModifiedProperties();
            }

            GUILayout.Space(10);
            if (GUILayout.Button("Preview bars"))
                barsAudioSpectrum.PreviewBars();
        }

    }
}