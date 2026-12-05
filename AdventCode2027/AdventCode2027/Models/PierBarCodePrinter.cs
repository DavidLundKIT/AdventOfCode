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

    public string? FindRepeatingPattern(string s)
    {
        var choices = s.Split(new char[]{ '?' }, StringSplitOptions.RemoveEmptyEntries).Distinct().ToArray() ?? new string[] { "r" };
        var pattern = FindRepeatingPattern(s, choices);
        return pattern;
    }

    public string? FindRepeatingPattern(string s, string[] choices)
    {
        int maxLen = s.Length / 2;
        string pattern = MakePattern(choices, maxLen);

        for (int len = 1; len <= maxLen; len++)
        {

            bool matches = IsValidBarCodePattern(s, pattern);
            if (matches)
                return pattern;
        }

        return null;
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

    public string MakePattern(string[] choices, int maxLen)
    {
        var pattern = new char[maxLen];
        for (int i = 0; i < maxLen; i++)
        {
            pattern[i] = choices[i % choices.Length][0];
        }
        return new string(pattern);
    }
}
