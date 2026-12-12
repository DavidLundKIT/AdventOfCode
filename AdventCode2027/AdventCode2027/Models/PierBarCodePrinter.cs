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
            var pattern = FindShortestPattern(kvp.Key);
            total += kvp.Value * pattern.Length;
        }
        return total;
    }

    public string FindShortestPattern(string input)
    {
        const string alphabet = "roygbv";

        foreach (char c in input)
            if (c != '?' && !alphabet.Contains(c))
                throw new ArgumentException($"Invalid character: {c}");

        for (int period = 1; period <= input.Length; period++)
        {
            var pattern = new char[period];
            var assigned = new bool[period];
            bool matches = true;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c == '?') continue;

                int slot = i % period;
                if (!assigned[slot])
                {
                    pattern[slot] = c;
                    assigned[slot] = true;
                }
                else if (pattern[slot] != c)
                {
                    matches = false;
                    break;
                }
            }

            if (!matches) continue;

            for (int i = 0; i < period; i++)
                if (!assigned[i]) pattern[i] = '?';

            return new string(pattern);
        }

        throw new InvalidOperationException("No matching period found.");
    }
}
