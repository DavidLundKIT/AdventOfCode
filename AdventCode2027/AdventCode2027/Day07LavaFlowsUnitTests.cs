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
        Assert.Equal(18360, shovel.X);
        Assert.Equal(14915, shovel.Y);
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

        public AtRule(decimal x, decimal y)
        {
            X = x;
            Y = y;
        }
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

        // Collect every rule for each location.
        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line.Length == 0)
                continue;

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
                        throw new FormatException(
                            "Cannot parse instruction: " + rawLine);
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

        if (!rules.ContainsKey(target))
            throw new KeyNotFoundException(
                "No instruction defines location " + target);

        var resolved = new Dictionary<string, Point>(StringComparer.Ordinal);
        var visiting = new HashSet<string>(StringComparer.Ordinal);

        bool TryResolve(string name, out Point point)
        {
            if (resolved.TryGetValue(name, out point))
                return true;

            List<Rule> locationRules;
            if (!rules.TryGetValue(name, out locationRules) ||
                !visiting.Add(name))
            {
                point = default(Point);
                return false;
            }

            try
            {
                bool found = false;
                Point candidate = default(Point);

                // Use any rule that can currently determine this location.
                foreach (Rule rule in locationRules)
                {
                    Point value;
                    if (!TryEvaluate(rule, out value))
                        continue;

                    if (!found)
                    {
                        candidate = value;
                        found = true;
                    }
                    else if (candidate.X != value.X ||
                             candidate.Y != value.Y)
                    {
                        throw new InvalidOperationException(
                            "Conflicting rules for location " + name);
                    }
                }

                if (!found)
                {
                    point = default(Point);
                    return false;
                }

                // Cache the result, then retry rules that may have depended
                // on this location during a circular reference.
                resolved[name] = candidate;

                foreach (Rule rule in locationRules)
                {
                    Point value;
                    if (TryEvaluate(rule, out value) &&
                        (candidate.X != value.X ||
                         candidate.Y != value.Y))
                    {
                        throw new InvalidOperationException(
                            "Conflicting rules for location " + name);
                    }
                }

                point = candidate;
                return true;
            }
            finally
            {
                visiting.Remove(name);
            }
        }

        bool TryEvaluate(Rule rule, out Point point)
        {
            if (rule is AtRule)
            {
                var at = (AtRule)rule;
                point = new Point(at.X, at.Y);
                return true;
            }

            if (rule is OffsetRule)
            {
                var offset = (OffsetRule)rule;
                Point origin;

                if (TryResolve(offset.Reference, out origin))
                {
                    point = new Point(
                        origin.X + offset.Dx,
                        origin.Y + offset.Dy);
                    return true;
                }
            }
            else if (rule is BetweenRule)
            {
                var between = (BetweenRule)rule;
                Point first, second;

                if (TryResolve(between.First, out first) &&
                    TryResolve(between.Second, out second))
                {
                    point = new Point(
                        (first.X + second.X) / 2m,
                        (first.Y + second.Y) / 2m);
                    return true;
                }
            }

            // A referenced location may be missing or unresolved.
            point = default(Point);
            return false;
        }

        Point result;
        if (!TryResolve(target, out result))
        {
            throw new InvalidOperationException(
                "Could not resolve " + target +
                " from the available instructions.");
        }

        return result;
    }

    private static decimal Number(Match match, string group)
    {
        return decimal.Parse(
            match.Groups[group].Value,
            CultureInfo.InvariantCulture);
    }
}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        string[] lines = File.ReadAllLines("instructions.txt");

//        Point shovel = LocationSolver.Find(lines, "SHOVEL");
//        Console.WriteLine(shovel);
//    }
//}