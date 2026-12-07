using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;
using System.IO;

namespace UIAudioTools.Subtitles.Editors
{
    [CustomEditor(typeof(SubtitlesData))]
    public class SubtitlesDataCustomInspector : Editor
    {
        SubtitlesData subtitlesData;
        private void OnEnable()
        {
            subtitlesData = target as SubtitlesData;
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Load from SRT"))
                LoadFromSRT();
            if (GUILayout.Button("Export as SRT"))
                ExportAsSRT();
            EditorGUILayout.EndHorizontal();
        }

        private void ExportAsSRT()
        {
            string path = EditorUtility.SaveFilePanel(
                string.Format("Save {0} as SRT", subtitlesData.name),
                Application.dataPath,
                subtitlesData.name,
                "srt"
            );

            if (path == null)
                return;
            File.WriteAllText(path, subtitlesData.GetSRTFormatedText());
        }

        private void LoadFromSRT()
        {
            string path = EditorUtility.OpenFilePanel(
                "Load from SRT File",
                Application.dataPath,
                "srt"
            );

            if (path == null)
                return;
            subtitlesData.LoadFromSRTFile(File.ReadAllText(path));
            EditorUtility.SetDirty(subtitlesData);
        }
    }
}