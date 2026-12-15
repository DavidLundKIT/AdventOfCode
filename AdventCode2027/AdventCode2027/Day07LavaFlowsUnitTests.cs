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

        Point shovel = LocationSolverPart1.Find(lines, "SHOVEL");
        Console.WriteLine(shovel); // 10185,13797
        Assert.Equal(10185, shovel.X);
        Assert.Equal(13797, shovel.Y);
    }

    [Fact]
    public void Day07_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day07data.txt");
        Assert.Equal(801, lines.Length);

        Point shovel = LocationSolverPart1.Find(lines, "SHOVEL");
        Console.WriteLine(shovel);
        Assert.Equal(18360, shovel.X);
        Assert.Equal(14915, shovel.Y);
    }

    [Fact]
    public void Day07_Part2_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day07data.txt");
        Assert.Equal(801, lines.Length);

        Point shovel = LocationSolver.Find(lines, "X");
        Console.WriteLine(shovel);
        Assert.Equal(0, shovel.X);
        Assert.Equal(0, shovel.Y);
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

    private sealed class RuleEntry
    {
        public string Location;
        public Rule Rule;

        public RuleEntry(string location, Rule rule)
        {
            Location = location;
            Rule = rule;
        }
    }

    public static Point Find(string[] lines, string target)
    {
        var entries = new List<RuleEntry>();
        var links = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

        // Parse the rules and connect each location to the other locations
        // mentioned in the same rule.
        foreach (string rawLine in lines)
        {
            string line = rawLine.Trim();
            if (line.Length == 0)
                continue;

            Match match;
            string name;
            Rule rule;
            string[] relatedLocations;

            match = AtPattern.Match(line);
            if (match.Success)
            {
                name = match.Groups["name"].Value;
                rule = new AtRule(Number(match, "x"), Number(match, "y"));
                relatedLocations = new[] { name };
            }
            else
            {
                match = OffsetPattern.Match(line);
                if (match.Success)
                {
                    name = match.Groups["name"].Value;
                    string reference = match.Groups["reference"].Value;

                    rule = new OffsetRule(
                        reference,
                        Number(match, "dx"),
                        Number(match, "dy"));

                    relatedLocations = new[] { name, reference };
                }
                else
                {
                    match = BetweenPattern.Match(line);
                    if (match.Success)
                    {
                        name = match.Groups["name"].Value;
                        string first = match.Groups["first"].Value;
                        string second = match.Groups["second"].Value;

                        rule = new BetweenRule(first, second);
                        relatedLocations = new[] { name, first, second };
                    }
                    else
                    {
                        throw new FormatException(
                            "Cannot parse instruction: " + rawLine);
                    }
                }
            }

            entries.Add(new RuleEntry(name, rule));
            ConnectLocations(links, relatedLocations);
        }

        if (!links.ContainsKey(target))
            throw new KeyNotFoundException(
                "Location " + target + " is not mentioned in the instructions.");

        // Keep only rules connected to the requested location.
        var connected = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<string>();
        pending.Push(target);

        while (pending.Count > 0)
        {
            string location = pending.Pop();
            if (!connected.Add(location))
                continue;

            HashSet<string> neighbors;
            if (links.TryGetValue(location, out neighbors))
            {
                foreach (string neighbor in neighbors)
                    pending.Push(neighbor);
            }
        }

        var relevantRules = new List<RuleEntry>();
        foreach (RuleEntry entry in entries)
        {
            if (connected.Contains(entry.Location))
                relevantRules.Add(entry);
        }

        var positions = new Dictionary<string, Point>(StringComparer.Ordinal);

        bool changed;
        do
        {
            changed = false;

            foreach (RuleEntry entry in relevantRules)
                ApplyRule(entry);
        }
        while (changed);

        Point result;
        if (!positions.TryGetValue(target, out result))
        {
            throw new InvalidOperationException(
                "Could not infer " + target +
                " from the available instructions.");
        }

        return result;

        void ApplyRule(RuleEntry entry)
        {
            if (entry.Rule is AtRule)
            {
                var at = (AtRule)entry.Rule;
                Assign(entry.Location, new Point(at.X, at.Y));
                return;
            }

            if (entry.Rule is OffsetRule)
            {
                var offset = (OffsetRule)entry.Rule;
                Point locationPoint;
                Point referencePoint;

                bool hasLocation =
                    positions.TryGetValue(entry.Location, out locationPoint);
                bool hasReference =
                    positions.TryGetValue(offset.Reference, out referencePoint);

                // Location = Reference + offset
                if (hasReference)
                {
                    Assign(
                        entry.Location,
                        new Point(
                            referencePoint.X + offset.Dx,
                            referencePoint.Y + offset.Dy));
                }

                // Reference = Location - offset
                if (hasLocation)
                {
                    Assign(
                        offset.Reference,
                        new Point(
                            locationPoint.X - offset.Dx,
                            locationPoint.Y - offset.Dy));
                }

                return;
            }

            var between = (BetweenRule)entry.Rule;
            Point midpoint, firstPoint, secondPoint;

            bool hasMidpoint =
                positions.TryGetValue(entry.Location, out midpoint);
            bool hasFirst =
                positions.TryGetValue(between.First, out firstPoint);
            bool hasSecond =
                positions.TryGetValue(between.Second, out secondPoint);

            // Midpoint = (First + Second) / 2
            if (hasFirst && hasSecond)
            {
                Assign(
                    entry.Location,
                    new Point(
                        (firstPoint.X + secondPoint.X) / 2m,
                        (firstPoint.Y + secondPoint.Y) / 2m));
            }

            // Second = 2 * Midpoint - First
            if (hasMidpoint && hasFirst)
            {
                Assign(
                    between.Second,
                    new Point(
                        2m * midpoint.X - firstPoint.X,
                        2m * midpoint.Y - firstPoint.Y));
            }

            // First = 2 * Midpoint - Second
            if (hasMidpoint && hasSecond)
            {
                Assign(
                    between.First,
                    new Point(
                        2m * midpoint.X - secondPoint.X,
                        2m * midpoint.Y - secondPoint.Y));
            }
        }

        void Assign(string location, Point candidate)
        {
            Point existing;
            if (positions.TryGetValue(location, out existing))
            {
                if (existing.X != candidate.X || existing.Y != candidate.Y)
                {
                    throw new InvalidOperationException(
                        "Conflicting rules for location " + location);
                }
            }
            else
            {
                positions.Add(location, candidate);
                changed = true;
            }
        }
    }

    private static void ConnectLocations(
        Dictionary<string, HashSet<string>> links,
        params string[] locations)
    {
        foreach (string location in locations)
        {
            if (!links.ContainsKey(location))
                links.Add(location, new HashSet<string>(StringComparer.Ordinal));
        }

        for (int i = 0; i < locations.Length; i++)
        {
            for (int j = i + 1; j < locations.Length; j++)
            {
                links[locations[i]].Add(locations[j]);
                links[locations[j]].Add(locations[i]);
            }
        }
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

//        Point x = LocationSolver.Find(lines, "X");
//        Console.WriteLine("X is at " + x);
//    }
//}