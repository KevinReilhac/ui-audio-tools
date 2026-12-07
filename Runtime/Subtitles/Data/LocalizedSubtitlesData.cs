#if LOCALIZATION_INSTALLED
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace UIAudioTools.Subtitles
{
    [CreateAssetMenu(fileName = "New Subtitles", menuName = "UIAudioTools/New Localized...")]
    public class LocalizedSubtitlesData : ASubtitles
    {
        [System.Serializable]
        public class LocalizedItem
        {
            [SerializeField] private string localizationCode;
            [SerializeField] private SubtitlesData subtitles;

            public string LocalizationCode => localizationCode;
            public SubtitlesData Subtitles => subtitles;
        }

        private Dictionary<string, SubtitlesData> localizedDict = null;

        [SerializeField] private List<LocalizedItem> localizedSubtitles;

        private SubtitlesData GetSubtitles()
        {
            if (localizedDict == null)
                localizedDict = localizedSubtitles.ToDictionary(item => item.LocalizationCode, item => item.Subtitles);
            return localizedDict.GetValueOrDefault(LocalizationSettings.SelectedLocale.Identifier.Code, null);
        }

        override public string GetLineByTime(float time)
        {
            SubtitlesData subtitlesData = GetSubtitles();

            if (subtitlesData == null)
            {
                Debug.LogErrorFormat("Subtitles not found for localization Code {0}", LocalizationSettings.SelectedLocale.Identifier.Code);
                return string.Empty;
            }

            return subtitlesData.GetLineByTime(time);
        }
    }
}
#endif