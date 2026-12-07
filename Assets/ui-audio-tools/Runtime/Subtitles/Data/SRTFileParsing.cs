
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;

internal static class SRTFileParsing
{
    private static readonly string LINE_SEPARATOR_REGEX = @"\r?\n";
    private static readonly string EMPTYLINE_REGEX = @"(?:\r?\n){2,}";
    public struct SRTBlock
    {
        public int lineIndex;
        public string beginTimeCode;
        public string endTimeCode;
        public string text;
    }

    public static List<SRTBlock> GetSRTBlocks(string fileContent)
    {
        List<SRTBlock> SRTBlocks = new List<SRTBlock>();

        string[] strSRTBlocks = Regex.Split(fileContent, EMPTYLINE_REGEX);
        int blockIndex = 0;
        foreach (string strBlock in strSRTBlocks)
        {
            blockIndex++;
            List<string> splitedBlock = new List<string>(Regex.Split(strBlock, LINE_SEPARATOR_REGEX));
            if (splitedBlock.Count < 3)
            {
                UnityEngine.Debug.LogErrorFormat("SRT Block {0} is invalid");
                continue;
            }
            string[] splitedTime = splitedBlock[1].Split(" --> ");
            if (splitedTime.Length < 2)
            {
                UnityEngine.Debug.LogErrorFormat("SRT Block {0} times line is invalid");
                continue;
            }

            SRTBlocks.Add(new SRTBlock()
            {
                lineIndex = blockIndex,
                beginTimeCode = splitedTime[0],
                endTimeCode = splitedTime[1],
                text = string.Join('\n', splitedBlock.GetRange(2, splitedBlock.Count - 2))
            });
        }
        return SRTBlocks;
    }
}