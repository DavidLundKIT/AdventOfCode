using AdventCode2027.Models;

namespace AdventCode2027;

public class Day11SprawlingWarehouseUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day11test.txt");
        Assert.Equal(12, lines.Length);
    }

    [Fact]
    public void Day11_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day11data.txt");
        Assert.Equal(177, lines.Length);
    }

}
