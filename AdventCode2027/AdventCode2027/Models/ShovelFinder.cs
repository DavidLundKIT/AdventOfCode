using System;
using System.Collections.Generic;
using System.Text;

namespace AdventCode2027.Models;

public class ShovelFinder
{
    public Dictionary<string, List<string>> LocusRules { get; set; } = new Dictionary<string, List<string>>();
    public Dictionary<string, Locus> LocusPositions { get; set; } = new Dictionary<string, Locus>();
    public Dictionary<Locus, HashSet<string>> LociAtPosition { get; set; } = new Dictionary<Locus, HashSet<string>>();

    public ShovelFinder(string[] lines)
    {
        LocusRules.Clear();

        foreach (var line in lines)
        {
            var parts = line.Split(" is ", StringSplitOptions.TrimEntries);
            if (!LocusRules.ContainsKey(parts[0]))

                LocusRules.Add(parts[0], new List<string>() { parts[1] });
            else
                LocusRules[parts[0]].Add(parts[1]);
        }
    }
}

public record Locus(double x, double y);
