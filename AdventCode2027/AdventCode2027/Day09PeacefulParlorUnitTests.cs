using AdventCode2027.Models;

namespace AdventCode2027;

public class Day09PeacefulParlorUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day09test.txt");
        Assert.Equal(6, lines.Length);
    }

    [Fact]
    public void Day09_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day09data.txt");
        Assert.Equal(140, lines.Length);
    }
}
