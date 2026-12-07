using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UIAudioTools.Subtitles
{
    [CreateAssetMenu(fileName = "New Subtitles", menuName = "UIAudioTools/New Subtitles...")]
    public class SubtitlesData : ASubtitles
    {
        [System.Serializable]
        public class TimeSpan
        {
            public static TimeSpan TimeSpanFromText(string text)
            {
                string[] splited = text.Split(':');

                if (splited.Length != 3)
                    return null;
                string[] secondsSplited = splited[2].Split(',');
                if (secondsSplited.Length != 2)
                    return null;

                if (!int.TryParse(splited[0], out int hours))
                    return null;
                if (!int.TryParse(splited[1], out int minutes))
                    return null;
                if (!int.TryParse(secondsSplited[0], out int seconds))
                    return null;
                if (!int.TryParse(secondsSplited[1], out int milliseconds))
                    return null;
                return new TimeSpan(hours, minutes, seconds, milliseconds);
            }

            [SerializeField] private int hours;
            [SerializeField] private int minutes;
            [SerializeField] private int seconds;
            [SerializeField] private int milliseconds;

            public TimeSpan(int hours, int minutes, int seconds, int milliseconds)
            {
                this.hours = hours;
                this.minutes = minutes;
                this.seconds = seconds;
                this.milliseconds = milliseconds;
            }

            public float TotalSeconds => hours * 3600 * minutes * 60 + seconds + (milliseconds / 1000);
            public int Milliseconds => milliseconds;
            public int Seconds => seconds;
            public int Minutes => minutes;
            public int Hours => hours;

            public override string ToString()
            {
                return string.Format("{0:00}:{1:00}:{2:00},{3:000}", hours, minutes, seconds, milliseconds);
            }
        }

        [System.Serializable]
        public class Line
        {
            [SerializeField] private TimeSpan beginTime;
            [SerializeField] private TimeSpan endTime;
            [SerializeField] private string text;

            public string Text => text;
            public TimeSpan BeginTime => beginTime;
            public TimeSpan EndTime => endTime;

            public bool IsInTime(float time)
            {
                return time >= beginTime.TotalSeconds && time < endTime.TotalSeconds;
            }

            public Line(TimeSpan beginTime, TimeSpan endTime, string text)
            {
                this.beginTime = beginTime;
                this.endTime = endTime;
                this.text = text;
            }
        }

        [SerializeField] private List<Line> lines;

        override public string GetLineByTime(float time)
        {
            foreach (Line line in lines)
            {
                if (line.IsInTime(time))
                    return line.Text;
            }

            return string.Empty;
        }

        #if UNITY_EDITOR
        internal void LoadFromSRTFile(string srtFileContent)
        {
            List<SRTFileParsing.SRTBlock> sRTBlocks = SRTFileParsing.GetSRTBlocks(srtFileContent);

            if (lines == null)
                lines = new List<Line>();
            else
                lines.Clear();
            foreach (SRTFileParsing.SRTBlock sRTBlock in sRTBlocks)
            {
                TimeSpan beginTimeSpan  = TimeSpan.TimeSpanFromText(sRTBlock.beginTimeCode);
                TimeSpan endTimeSpan    = TimeSpan.TimeSpanFromText(sRTBlock.endTimeCode);
                if (beginTimeSpan == null)
                {
                    Debug.LogErrorFormat("{0} is not an srt time format", sRTBlock.beginTimeCode);
                    continue;
                }
                if (endTimeSpan == null)
                {
                    Debug.LogErrorFormat("{0} is not an srt time format", sRTBlock.endTimeCode);
                    continue;
                }

                lines.Add(new Line(beginTimeSpan, endTimeSpan, sRTBlock.text));
            }
        }

        internal string GetSRTFormatedText()
        {
            StringBuilder stringBuilder = new StringBuilder();
            int lineIndex = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                lineIndex = i + 1;
                stringBuilder.AppendLine(lineIndex.ToString());
                stringBuilder.AppendFormat("{0} --> {1}\n", lines[i].BeginTime, lines[i].EndTime);
                stringBuilder.AppendLine(lines[i].Text);
                stringBuilder.AppendLine();
            }

            return stringBuilder.ToString();
        }
        #endif
    }
}
