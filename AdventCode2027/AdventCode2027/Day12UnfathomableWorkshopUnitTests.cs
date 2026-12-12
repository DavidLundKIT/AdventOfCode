using AdventCode2027.Models;

namespace AdventCode2027;

public class Day12UnfathomableWorkshopUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day12test.txt");
        Assert.Equal(58, lines.Length);
    }

    [Fact]
    public void Day12_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day12data.txt");
        Assert.Equal(1546, lines.Length);
    }
}
