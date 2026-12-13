using AdventCode2027.Models;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AdventCode2027;

public class Day07LavaFlowsUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day07test.txt");
        Assert.Equal(8, lines.Length);

        Point shovel = LocationSolver.Find(lines, "SHOVEL");
        Console.WriteLine(shovel); // 10185,13797
        Assert.Equal(10185, shovel.X);
        Assert.Equal(13797, shovel.Y);
    }

    [Fact]
    public void Day07_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day07data.txt");
        Assert.Equal(801, lines.Length);

        Point shovel = LocationSolver.Find(lines, "SHOVEL");
        Console.WriteLine(shovel); 
        Assert.Equal(10185, shovel.X);
        Assert.Equal(13797, shovel.Y);
    }
}

public struct Point
{
    public decimal X { get; }
    public decimal Y { get; }

    public Point(decimal x, decimal y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return X.ToString(CultureInfo.InvariantCulture) + "," +
               Y.ToString(CultureInfo.InvariantCulture);
    }
}

public static class LocationSolver
{
    private static readonly Regex AtPattern = new Regex(
        @"^(?<name>[A-Z]+)\s+is\s+at\s+(?<x>[+-]?\d+)\s*,\s*(?<y>[+-]?\d+)$");

    private static readonly Regex OffsetPattern = new Regex(
        @"^(?<name>[A-Z]+)\s+is\s+(?<dx>[+-]?\d+)\s*,\s*(?<dy>[+-]?\d+)\s+from\s+(?<reference>[A-Z]+)$");

    private static readonly Regex BetweenPattern = new Regex(
        @"^(?<name>[A-Z]+)\s+is\s+between\s+(?<first>[A-Z]+)\s+and\s+(?<second>[A-Z]+)$");

    private abstract class Rule { }

    private sealed class AtRule : Rule
    {
        public decimal X, Y;
        public AtRule(decimal x, decimal y) { X = x; Y = y; }
    }

    private sealed class OffsetRule : Rule
    {
        public string Reference;
        public decimal Dx, Dy;

        public OffsetRule(string reference, decimal dx, decimal dy)
        {
            Reference = reference;
            Dx = dx;
            Dy = dy;
        }
    }

    private sealed class BetweenRule : Rule
    {
        public string First, Second;

        public BetweenRule(string first, string second)
        {
            First = first;
            Second = second;
        }
    }

    public static Point Find(string[] lines, string target)
    {
        var rules = new Dictionary<string, List<Rule>>(StringComparer.Ordinal);

        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line.Length == 0) continue;

            Match match;
            string name;
            Rule rule;

            match = AtPattern.Match(line);
            if (match.Success)
            {
                name = match.Groups["name"].Value;
                rule = new AtRule(Number(match, "x"), Number(match, "y"));
            }
            else
            {
                match = OffsetPattern.Match(line);
                if (match.Success)
                {
                    name = match.Groups["name"].Value;
                    rule = new OffsetRule(
                        match.Groups["reference"].Value,
                        Number(match, "dx"),
                        Number(match, "dy"));
                }
                else
                {
                    match = BetweenPattern.Match(line);
                    if (match.Success)
                    {
                        name = match.Groups["name"].Value;
                        rule = new BetweenRule(
                            match.Groups["first"].Value,
                            match.Groups["second"].Value);
                    }
                    else
                    {
                        throw new FormatException("Cannot parse instruction: " + rawLine);
                    }
                }
            }

            List<Rule> locationRules;
            if (!rules.TryGetValue(name, out locationRules))
            {
                locationRules = new List<Rule>();
                rules.Add(name, locationRules);
            }

            locationRules.Add(rule);
        }

        // Make sure every referenced location has at least one rule.
        foreach (var entry in rules)
        {
            foreach (Rule rule in entry.Value)
            {
                foreach (string reference in References(rule))
                {
                    if (!rules.ContainsKey(reference))
                        throw new KeyNotFoundException(
                            entry.Key + " references undefined location " + reference);
                }
            }
        }

        var positions = new Dictionary<string, Point>(StringComparer.Ordinal);

        // Repeatedly apply whichever rules have known inputs.
        bool changed;
        do
        {
            changed = false;

            foreach (var entry in rules)
            {
                foreach (Rule rule in entry.Value)
                {
                    Point candidate;
                    if (!TryEvaluate(rule, positions, out candidate))
                        continue;

                    Point existing;
                    if (positions.TryGetValue(entry.Key, out existing))
                    {
                        if (existing.X != candidate.X || existing.Y != candidate.Y)
                            throw new InvalidOperationException(
                                "Conflicting rules for location " + entry.Key);
                    }
                    else
                    {
                        positions.Add(entry.Key, candidate);
                        changed = true;
                    }
                }
            }
        }
        while (changed);

        if (!rules.ContainsKey(target))
            throw new KeyNotFoundException("No instruction defines location " + target);

        Point result;
        if (!positions.TryGetValue(target, out result))
            throw new InvalidOperationException(
                "Could not resolve " + target +
                ". The rules may contain a cycle or lack an absolute coordinate.");

        // Check every rule in the target's dependency chain.
        var verified = new HashSet<string>(StringComparer.Ordinal);

        void Verify(string name)
        {
            if (!verified.Add(name)) return;

            foreach (Rule rule in rules[name])
            {
                Point ignored;
                if (!TryEvaluate(rule, positions, out ignored))
                    throw new InvalidOperationException(
                        "Could not verify every rule for location " + name);

                foreach (string reference in References(rule))
                    Verify(reference);
            }
        }

        Verify(target);
        return result;
    }

    private static bool TryEvaluate(
        Rule rule, Dictionary<string, Point> positions, out Point result)
    {
        if (rule is AtRule)
        {
            var at = (AtRule)rule;
            result = new Point(at.X, at.Y);
            return true;
        }

        if (rule is OffsetRule)
        {
            var offset = (OffsetRule)rule;
            Point origin;

            if (positions.TryGetValue(offset.Reference, out origin))
            {
                result = new Point(origin.X + offset.Dx, origin.Y + offset.Dy);
                return true;
            }
        }
        else if (rule is BetweenRule)
        {
            var between = (BetweenRule)rule;
            Point first, second;

            if (positions.TryGetValue(between.First, out first) &&
                positions.TryGetValue(between.Second, out second))
            {
                result = new Point(
                    (first.X + second.X) / 2m,
                    (first.Y + second.Y) / 2m);
                return true;
            }
        }

        result = default(Point);
        return false;
    }

    private static IEnumerable<string> References(Rule rule)
    {
        if (rule is OffsetRule)
        {
            yield return ((OffsetRule)rule).Reference;
        }
        else if (rule is BetweenRule)
        {
            var between = (BetweenRule)rule;
            yield return between.First;
            yield return between.Second;
        }
    }

    private static decimal Number(Match match, string group)
    {
        return decimal.Parse(
            match.Groups[group].Value, CultureInfo.InvariantCulture);
    }
}