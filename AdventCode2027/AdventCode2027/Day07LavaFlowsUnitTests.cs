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
        var rules = new Dictionary<string, Rule>(StringComparer.Ordinal);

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

            if (rules.ContainsKey(name))
                throw new FormatException("Duplicate location: " + name);

            rules.Add(name, rule);
        }

        var resolved = new Dictionary<string, Point>(StringComparer.Ordinal);
        var visiting = new HashSet<string>(StringComparer.Ordinal);

        Point Resolve(string name)
        {
            Point known;
            if (resolved.TryGetValue(name, out known))
                return known;

            Rule rule;
            if (!rules.TryGetValue(name, out rule))
                throw new KeyNotFoundException("No instruction defines location " + name);

            if (!visiting.Add(name))
                throw new InvalidOperationException("Circular location instructions involve " + name);

            try
            {
                Point result;

                if (rule is AtRule)
                {
                    var at = (AtRule)rule;
                    result = new Point(at.X, at.Y);
                }
                else if (rule is OffsetRule)
                {
                    var offset = (OffsetRule)rule;
                    Point origin = Resolve(offset.Reference);
                    result = new Point(origin.X + offset.Dx, origin.Y + offset.Dy);
                }
                else
                {
                    var between = (BetweenRule)rule;
                    Point a = Resolve(between.First);
                    Point b = Resolve(between.Second);
                    result = new Point((a.X + b.X) / 2m, (a.Y + b.Y) / 2m);
                }

                resolved[name] = result;
                return result;
            }
            finally
            {
                visiting.Remove(name);
            }
        }

        return Resolve(target);
    }

    private static decimal Number(Match match, string group)
    {
        return decimal.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);
    }
}

