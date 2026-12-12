using AdventCode2027.Models;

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
    }

    [Fact]
    public void RunTestCode_Part1_OK()
    {
        long acc = 2026;
        acc = Day11TestCode.Run(acc);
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
        acc = Day11Part1Code.Run(acc);
        Assert.Equal(35083925, acc);
    }
}
