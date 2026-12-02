namespace AdventCode2027.Models;

public class PathFinder
{
    private const string KPath = "roygbv";
    public char[] chPathArr { get; set; }
    public Dictionary<char, int> OffsetDict { get; set; }
    public Dictionary<char, int> ProgramDict { get; set; }

    public PathFinder()
    {
        var chPath = KPath.ToCharArray();
        OffsetDict = new Dictionary<char, int>();
        ProgramDict = new Dictionary<char, int>();
        for (int i = 0; i < chPath.Length; i++)
        {
            OffsetDict[chPath[i]] = i + 1;
        }
        chPathArr = chPath;
    }

    public int CalculateLength(char prev, char next)
    {
        int result = OffsetDict[next] - OffsetDict[prev];

        return result <= 0 ? result + 6 : result;
    }

    public int CalculateTotalLength(string program, char chStart)
    {
        int totalLength = 0;
        char prevChar = chStart;
        int idx = 0;
        while (idx < program.Length)
        {
            char nextChar = program[idx];
            totalLength += CalculateLength(prevChar, nextChar);
            prevChar = nextChar;
            idx++;
        }
        return totalLength;
    }

    public int CalculateExtendedTotalLength(string program, char chStart)
    {
        InitProgramDictionary(program);

        int totalLength = 0;
        int maxLength = 0;
        char prevChar = chStart;
        do
        {
            maxLength = FindMaxExistingLength(prevChar, out char nextChar);
            if (prevChar == nextChar)
            {
                totalLength += (maxLength * ProgramDict[nextChar]);
                ProgramDict[nextChar] = 0;
            }
            else
            {
                totalLength += maxLength;
                ProgramDict[nextChar] -= 1;
            }
            prevChar = nextChar;
        } while (maxLength > 0);
        return totalLength;
    }

    /// <summary>
    /// Finds next length correctly
    /// </summary>
    /// <param name="chStart"></param>
    /// <param name="nextChar"></param>
    /// <returns></returns>
    public int FindMaxExistingLength(char chStart, out char nextChar)
    {
        int maxLength = 0;
        nextChar = chStart;
        foreach (var nowChar in chPathArr)
        {
            if (!ProgramDict.ContainsKey(nowChar) || ProgramDict[nowChar] == 0)
            {
                continue;
            }
            int length = CalculateLength(chStart, nowChar);
            if (length > maxLength)
            {
                maxLength = length;
                nextChar = nowChar;
            }
        }
        return maxLength;
    }

    private void InitProgramDictionary(string program)
    {
        ProgramDict.Clear();

        foreach (char ch in chPathArr)
        {
            ProgramDict[ch] = 0;
        }
        for (int i = 0; i < program.Length; i++)
        {
            if (ProgramDict.ContainsKey(program[i]))
            {
                ProgramDict[program[i]] += 1;
            }
            else
            {
                ProgramDict[program[i]] = 1;
            }
        }
    }
}