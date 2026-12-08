using AdventCode2027.Models;

namespace AdventCode2027;

public class Day07LavaFlowsUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day07test.txt");
        Assert.Equal(8, lines.Length);
    }

    [Fact]
    public void Day07_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day07data.txt");
        Assert.Equal(801, lines.Length);
    }

}
