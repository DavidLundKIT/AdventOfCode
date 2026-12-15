using AdventCode2027.Models;
using System.Numerics;

namespace AdventCode2027;

public class Day11SprawlingWarehouseUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day11test.txt");
        Assert.Equal(12, lines.Length);

        var lc = new LogisticsCalculator(lines);
        Assert.Equal(12, lc.Program.Count);
        lc.DumpProgram("Day11testDump.cs");

        long acc = 2026;
        acc = lc.TestCodeRun(acc);
        Assert.Equal(3545, acc);
    }

    [Fact]
    public void Day11_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day11data.txt");
        Assert.Equal(177, lines.Length);

        var lc = new LogisticsCalculator(lines);
        Assert.Equal(177, lc.Program.Count);
        lc.DumpProgram("Day11dataDump.cs");

        long acc = 2026;
        acc = lc.Part1CodeRun(acc);
        Assert.Equal(35083925, acc);
    }

    [Fact]
    public void ReadTestData_Part2_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day11test.txt");
        Assert.Equal(12, lines.Length);

        var lc = new LogisticsCalculator(lines);
        Assert.Equal(12, lc.Program.Count);
        //lc.DumpProgram("Day11testDump.cs");

        long acc = 2026;
        BigInteger result = lc.CountInputsForOutput(acc);
        Assert.Equal(40, result);
        var lvalues = lc.FindInputsForOutput(acc);
        Assert.Equal(40, lvalues.Count);
    }

    [Fact]
    public void Day11_Part2_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day11data.txt");
        Assert.Equal(177, lines.Length);

        var lc = new LogisticsCalculator(lines);
        Assert.Equal(177, lc.Program.Count);
        //lc.DumpProgram("Day11dataDump.cs");

        long acc = 2026;
        BigInteger result = lc.CountInputsForOutput(acc);
        Assert.Equal(133742684096692, result);
    }
}
