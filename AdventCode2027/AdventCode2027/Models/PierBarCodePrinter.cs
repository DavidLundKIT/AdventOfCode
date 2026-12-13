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

    /// <summary>
    /// I had a brute force version first. See previous git versions. Worked for part 1
    /// Part2 was taking along time just for the test data.
    /// 
    /// Prompted Codex with test data and test result:
    /// In a c# program, I have a long string consisting of multiple instances of the 
    /// letters "r", "o", "y", "g", "b", and "v". 
    /// The string has has multiple occurrenecs of "?" which stands for any one of the other characters. 
    /// I need to figure the shortest pattern that when repeated, will match the whole string. 
    /// For example the long string {{{Test data added here}}} .
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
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

            //return new string(pattern);
            var result = new string(pattern);
            result = result.Replace("?", "b");
            return result;
        }

        throw new InvalidOperationException("No matching period found.");
    }
}
