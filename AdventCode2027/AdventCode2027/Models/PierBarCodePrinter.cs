namespace AdventCode2027.Models;

public class PierBarCodePrinter
{
    public Dictionary<string, int> BarCodes { get; set; } = new Dictionary<string, int>();

    public PierBarCodePrinter(string[] lines)
    {
        BarCodes.Clear();

        foreach (var line in lines)
        {
            if (BarCodes.ContainsKey(line))
            {
                BarCodes[line]++;
            }
            else
            {
                BarCodes[line] = 1;
            }
        }
    }

    public int TotalInstructionCount()
    {
        int total = 0;
        foreach (var kvp in BarCodes)
        {
            var pattern = FindRepeatingPattern(kvp.Key);
            total += kvp.Value * pattern.Length;
        }
        return total;
    }

    public string FindRepeatingPattern(string s)
    {
        var choices = s.ToCharArray().Distinct().Where(c => c != '?').ToArray();
        if (choices.Length == 0)
        {
            choices = new char[] { 'b' };
        }
        var len = s.Length;
        foreach (string pattern in GeneratePatterns(choices, len))
        {
            if (IsValidBarCodePattern(s, pattern))
            {
                return pattern;
            }
        }
        return string.Empty;
    }

    public bool IsValidBarCodePattern(string s, string pattern)
    {
        int len = pattern.Length;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] != '?' && s[i] != pattern[i % len])
            {
                return false;
            }
        }

        return true;
    }

    public  IEnumerable<string> GeneratePatterns(char[] choices, int maxLength)
    {
        for (int length = 1; length <= maxLength; length++)
        {
            foreach (var pattern in GenerateLength(choices, length))
                yield return pattern;
        }
    }

    private  IEnumerable<string> GenerateLength(char[] choices, int length)
    {
        if (length == 0)
        {
            yield return "";
            yield break;
        }

        foreach (var prefix in GenerateLength(choices, length - 1))
        {
            foreach (char c in choices)
            {
                yield return prefix + c;
            }
        }
    }
}
