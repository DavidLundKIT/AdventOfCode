using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;

namespace AdventCode2027.Models;

public class LogisticsCalculator
{
    private readonly List<Instruction> _instructions = new();

    public List<string> Program { get; set; }


    public long Acc { get; set; }

    public LogisticsCalculator(string[] lines)
    {
        Program = new List<string>();

        foreach (var line in lines)
        {
            _instructions.Add(ParseInstruction(line));

            var parts = line.Split(" if " , StringSplitOptions.RemoveEmptyEntries);
            string codeLine;
            if (parts.Length > 1)
                codeLine = $"if ({parts[1]})  {parts[0]} ;";
            else
                codeLine = $"{parts[0]} ;";
            Program.Add(codeLine);
        }
    }

    /// <summary>
    /// Returns every input that produces <paramref name="output"/> when this
    /// calculator's input program is run.
    /// </summary>
    public List<long> FindInputsForOutput(long output)
    {
        var matches = new List<long>();
        foreach (var range in FindInputRangesForOutput(output))
        {
            for (var input = range.Min; ; input++)
            {
                matches.Add(input);
                if (input == range.Max)
                    break;
            }
        }

        return matches;
    }

    /// <summary>
    /// Counts all inputs in the Int64 range that produce <paramref name="output"/>.
    /// </summary>
    public BigInteger CountInputsForOutput(long output) =>
        FindInputRangesForOutput(output)
            .Aggregate(BigInteger.Zero, (count, range) => count + (BigInteger)range.Max - range.Min + 1);

    private List<LongRange> FindInputRangesForOutput(long output)
    {
        var ranges = new List<LongRange> { new(output, output) };

        for (var index = _instructions.Count - 1; index >= 0; index--)
        {
            var instruction = _instructions[index];
            var previousRanges = new List<LongRange>();
            foreach (var range in ranges)
            {
                if (instruction.Condition == ConditionKind.None)
                {
                    AddInverseRanges(previousRanges, range, instruction);
                    continue;
                }

                BigInteger takenMin;
                BigInteger takenMax;
                BigInteger skippedMin;
                BigInteger skippedMax;
                if (instruction.Condition == ConditionKind.LessThan)
                {
                    takenMin = long.MinValue;
                    takenMax = (BigInteger)instruction.Threshold - 1;
                    skippedMin = instruction.Threshold;
                    skippedMax = long.MaxValue;
                }
                else
                {
                    takenMin = (BigInteger)instruction.Threshold + 1;
                    takenMax = long.MaxValue;
                    skippedMin = long.MinValue;
                    skippedMax = instruction.Threshold;
                }

                var takenRanges = new List<LongRange>();
                AddInverseRanges(takenRanges, range, instruction);
                foreach (var takenRange in takenRanges)
                    AddClippedRange(previousRanges, takenRange, takenMin, takenMax);

                AddClippedRange(previousRanges, range, skippedMin, skippedMax);
            }

            ranges = MergeAdjacentRanges(previousRanges);
        }

        return ranges;
    }

    private static void AddInverseRanges(List<LongRange> ranges, LongRange output, Instruction instruction)
    {
        BigInteger first;
        BigInteger last;
        if (instruction.Operation == OperationKind.Add)
        {
            first = (BigInteger)output.Min - instruction.Value;
            last = (BigInteger)output.Max - instruction.Value;
        }
        else
        {
            first = (BigInteger)instruction.Value - output.Max;
            last = (BigInteger)instruction.Value - output.Min;
        }

        var modulus = BigInteger.One << 64;
        var min = new BigInteger(long.MinValue);
        var max = new BigInteger(long.MaxValue);
        AddWrappedIntersection(ranges, first, last, -modulus, min - 1, modulus);
        AddWrappedIntersection(ranges, first, last, min, max, BigInteger.Zero);
        AddWrappedIntersection(ranges, first, last, max + 1, modulus, -modulus);
    }

    private static void AddWrappedIntersection(
        List<LongRange> ranges,
        BigInteger first,
        BigInteger last,
        BigInteger bandMin,
        BigInteger bandMax,
        BigInteger wrapOffset)
    {
        var intersectionMin = BigInteger.Max(first, bandMin);
        var intersectionMax = BigInteger.Min(last, bandMax);
        if (intersectionMin <= intersectionMax)
        {
            ranges.Add(new LongRange(
                (long)(intersectionMin + wrapOffset),
                (long)(intersectionMax + wrapOffset)));
        }
    }

    private static void AddClippedRange(
        List<LongRange> ranges,
        LongRange range,
        BigInteger min,
        BigInteger max)
    {
        var clippedMin = BigInteger.Max(range.Min, min);
        var clippedMax = BigInteger.Min(range.Max, max);
        if (clippedMin <= clippedMax)
            ranges.Add(new LongRange((long)clippedMin, (long)clippedMax));
    }

    private static List<LongRange> MergeAdjacentRanges(List<LongRange> ranges)
    {
        ranges.Sort(static (left, right) => left.Min.CompareTo(right.Min));
        var merged = new List<LongRange>(ranges.Count);

        foreach (var range in ranges)
        {
            if (merged.Count > 0)
            {
                var previous = merged[^1];
                if ((BigInteger)range.Min <= (BigInteger)previous.Max + 1)
                {
                    merged[^1] = previous with { Max = Math.Max(previous.Max, range.Max) };
                    continue;
                }
            }

            merged.Add(range);
        }

        return merged;
    }

    private static Instruction ParseInstruction(string line)
    {
        var parts = line.Split(" if ", 2, StringSplitOptions.TrimEntries);
        var assignment = parts[0].Split(" = ", 2, StringSplitOptions.TrimEntries);
        if (assignment.Length != 2 || assignment[0] != "acc")
            throw new FormatException($"Invalid logistics instruction: {line}");

        var expression = assignment[1];
        OperationKind operation;
        long value;

        if (expression.StartsWith("acc + ", StringComparison.Ordinal))
        {
            operation = OperationKind.Add;
            value = long.Parse(expression[6..], CultureInfo.InvariantCulture);
        }
        else if (expression.EndsWith(" - acc", StringComparison.Ordinal))
        {
            operation = OperationKind.ConstantMinusAccumulator;
            value = long.Parse(expression[..^6], CultureInfo.InvariantCulture);
        }
        else
        {
            throw new FormatException($"Invalid logistics operation: {line}");
        }

        if (parts.Length == 1)
            return new Instruction(operation, value, ConditionKind.None, 0);

        var condition = parts[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (condition.Length != 3 || condition[0] != "acc")
            throw new FormatException($"Invalid logistics condition: {line}");

        var conditionKind = condition[1] switch
        {
            "<" => ConditionKind.LessThan,
            ">" => ConditionKind.GreaterThan,
            _ => throw new FormatException($"Invalid logistics condition: {line}")
        };

        return new Instruction(
            operation,
            value,
            conditionKind,
            long.Parse(condition[2], CultureInfo.InvariantCulture));
    }

    private enum OperationKind
    {
        Add,
        ConstantMinusAccumulator
    }

    private enum ConditionKind
    {
        None,
        LessThan,
        GreaterThan
    }

    private readonly record struct Instruction(
        OperationKind Operation,
        long Value,
        ConditionKind Condition,
        long Threshold);

    private readonly record struct LongRange(long Min, long Max);

    public void DumpProgram(string filename)
    {
        string baseDir = AppContext.BaseDirectory;
        string filePath = $"{baseDir}\\Data\\{filename}";
        File.WriteAllLines(filePath, Program);
    }

    public long TestCodeRun(long acc)
    {
        if (acc < 460) acc = acc + 48;
        acc = 1538 - acc;
        if (acc > 1055) acc = 2109 - acc;
        acc = acc + 513;
        if (acc > 1554) acc = acc + -8;
        acc = 3937 - acc;
        if (acc > 2385) acc = 4773 - acc;
        if (acc > 2380) acc = acc + 1;
        if (acc < 2382) acc = 4765 - acc;
        if (acc < 2384) acc = acc + -1;
        if (acc < 2385) acc = 4769 - acc;
        acc = acc + -359;
        return acc;
    }

    public long Part1CodeRun(long acc)
    {
        acc = acc + 1864688890;
        if (acc > 11603822685287) acc = 23122812360102 - acc;
        if (acc < -26393971484583) acc = -52499068695024 - acc;
        acc = -14578244713846 - acc;
        if (acc > -11936830312002) acc = acc + 762513762704;
        acc = acc + -993;
        if (acc < 440543023998) acc = acc + -259653473316;
        if (acc < -7062851741970) acc = -14075384426863 - acc;
        acc = acc + 168;
        if (acc < 7667568149915) acc = acc + -1965611523748;
        acc = 3296249866854 - acc;
        if (acc > 5026819477176) acc = acc + 2314985174098;
        if (acc > 2787733006284) acc = 5611235041398 - acc;
        acc = -6053740825489 - acc;
        if (acc < 2238776426560) acc = acc + -221014454860;
        acc = -6274755282059 - acc;
        if (acc > 1289724153387) acc = acc + 890347013833;
        if (acc < -2689757295880) acc = acc + 6365771462169;
        acc = acc + 341;
        acc = 981363193077 - acc;
        acc = acc + 354;
        if (acc > 2821110734871) acc = acc + 669361333891;
        if (acc > 835004717828) acc = 1650724527100 - acc;
        acc = acc + -506;
        if (acc > -929111713188) acc = acc + 121825858547;
        acc = -1767084872039 - acc;
        if (acc < -890361892738) acc = acc + 1798624178424;
        if (acc < -343137569936) acc = acc + -38542348448;
        if (acc > -910320954059) acc = acc + 37124026906;
        if (acc > 13322332179) acc = 30120984823 - acc;
        if (acc < -450915116310) acc = -905854247959 - acc;
        acc = -441983256928 - acc;
        if (acc < -221511445564) acc = acc + 230557275402;
        if (acc < -6380006896) acc = acc + -24034417980;
        acc = acc + 814;
        if (acc < -118085198066) acc = -235460397915 - acc;
        if (acc < -54141651940) acc = -108060810665 - acc;
        if (acc > 2872345762) acc = acc + 5607505691;
        acc = acc + -111;
        if (acc > 13306322336) acc = acc + 1253120688;
        acc = acc + 211;
        if (acc > 2075140501) acc = acc + 3893673966;
        if (acc < -16902970946) acc = -34102728478 - acc;
        acc = acc + -754;
        acc = 2872699736 - acc;
        acc = acc + -965;
        if (acc > 1439951208) acc = acc + -18235818980;
        if (acc > -10832535387) acc = acc + 1991579083;
        acc = -13371542258 - acc;
        if (acc < -10637937848) acc = acc + -826379727;
        acc = acc + 353;
        if (acc < -7079963228) acc = -14197920728 - acc;
        if (acc < 912747654) acc = acc + -857290419;
        if (acc > -2744677276) acc = acc + 758280874;
        if (acc < 2580372018) acc = acc + -840458604;
        if (acc > 2562792816) acc = acc + 190407133;
        if (acc < -2235499964) acc = -4422851119 - acc;
        acc = 2163512002 - acc;
        if (acc > 4080913525) acc = acc + 191569613;
        acc = 2355081493 - acc;
        if (acc > -868353090) acc = acc + 126355402;
        if (acc > 1236658287) acc = acc + -3403533662;
        acc = -922096745 - acc;
        acc = acc + -773;
        if (acc < 484141150) acc = acc + -197751230;
        acc = -1119850427 - acc;
        if (acc < -553664796) acc = -1119851416 - acc;
        if (acc > 339245470) acc = acc + -878416359;
        if (acc > 167419181) acc = acc + 50869222;
        acc = -143107418 - acc;
        if (acc < -71059684) acc = acc + 465956771;
        if (acc < 104637257) acc = acc + -17206542;
        acc = 305644156 - acc;
        if (acc < 247764372) acc = acc + -53564433;
        if (acc > 126469351) acc = acc + -269875384;
        if (acc > 13262733) acc = acc + 22220388;
        if (acc < -70499020) acc = acc + -72427;
        acc = acc + -55;
        if (acc < 55091177) acc = acc + -15889207;
        acc = -11535380 - acc;
        if (acc > -5459193) acc = acc + -154081493;
        if (acc < -62732754) acc = acc + -1539077;
        acc = acc + -442;
        acc = -167156452 - acc;
        if (acc > -134711819) acc = acc + 1949831;
        acc = acc + 105;
        if (acc < -82428156) acc = acc + 78827227;
        if (acc < -43189818) acc = -86379637 - acc;
        acc = -46582601 - acc;
        if (acc < -5142253) acc = acc + -2490047;
        if (acc > -32196441) acc = acc + 2904456;
        acc = -46167000 - acc;
        acc = acc + 471;
        if (acc < -23082877) acc = -46165755 - acc;
        if (acc > -1196719) acc = acc + 389831;
        acc = acc + -796;
        if (acc < -11591095) acc = -23182191 - acc;
        if (acc < -5844806) acc = -11689613 - acc;
        acc = -5942843 - acc;
        if (acc < -2462154) acc = acc + -40396;
        if (acc > -5565131) acc = acc + 268215;
        if (acc < -5884721) acc = acc + -97451;
        if (acc > -1392093) acc = acc + 96200;
        if (acc < -2818428) acc = -5636857 - acc;
        acc = acc + 207;
        if (acc < -854444) acc = acc + -188273;
        acc = acc + -750;
        if (acc < -1376134) acc = acc + 1628203;
        if (acc < -557011) acc = acc + 817543;
        acc = -295782 - acc;
        if (acc < -316661) acc = acc + -69201;
        if (acc < -181718) acc = acc + 445745;
        if (acc > 78898) acc = acc + 7150;
        if (acc < 238286) acc = acc + -10715;
        acc = 77920 - acc;
        if (acc > 39490) acc = acc + -233715;
        if (acc < -77754) acc = acc + 116648;
        acc = acc + 338;
        if (acc > 15995) acc = acc + 1513;
        acc = -36468 - acc;
        acc = acc + -261;
        if (acc < -18649) acc = acc + 59416;
        if (acc > 31231) acc = acc + 5147;
        if (acc > 13610) acc = 27221 - acc;
        acc = -5617 - acc;
        acc = acc + 718;
        acc = -4207 - acc;
        if (acc < -2081) acc = acc + 16384;
        acc = acc + 871;
        acc = 13933 - acc;
        acc = acc + -16;
        acc = 13528 - acc;
        acc = acc + 979;
        if (acc > 7571) acc = acc + -8192;
        acc = 6878 - acc;
        acc = acc + 670;
        acc = 7756 - acc;
        acc = acc + -777;
        acc = 5484 - acc;
        if (acc > 2577) acc = acc + -4096;
        acc = acc + -847;
        acc = -1268 - acc;
        if (acc > -951) acc = acc + -2048;
        acc = acc + -263;
        acc = -3617 - acc;
        acc = acc + 423;
        acc = -1668 - acc;
        acc = acc + 590;
        if (acc < -121) acc = acc + 1024;
        if (acc < 391) acc = acc + 512;
        acc = 639 - acc;
        if (acc > -8) acc = -15 - acc;
        acc = acc + 200;
        acc = 1107 - acc;
        acc = acc + 944;
        if (acc > 1986) acc = 3973 - acc;
        acc = 3885 - acc;
        acc = acc + 415;
        acc = 4872 - acc;
        if (acc < 2495) acc = 4989 - acc;
        acc = acc + 842;
        if (acc < 3369) acc = acc + 32;
        acc = 5823 - acc;
        if (acc > 2438) acc = acc + -16;
        acc = acc + 64;
        acc = 4212 - acc;
        acc = acc + 592;
        if (acc < 2310) acc = 4619 - acc;
        if (acc > 2313) acc = acc + -4;
        acc = 4984 - acc;
        acc = acc + 279;
        acc = 5536 - acc;
        acc = acc + 255;
        if (acc > 2839) acc = acc + -2;
        if (acc > 2838) acc = 5677 - acc;
        acc = 5108 - acc;
        acc = acc + -244;
        return acc;
    }
}
