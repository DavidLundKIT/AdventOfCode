using AdventCode2027.Models;

namespace AdventCode2027;

public class Day10IcyExpanseUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day10test.txt");
        Assert.Equal(25, lines.Length);

        var mapper = new IcyExpanseMapper(lines);
        Assert.Equal(3, mapper.Maps.Count);

        var actual = mapper.TotalStepsProduct();

        Assert.Equal(48384, actual);
    }

    [Fact]
    public void Day10_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day10data.txt");
        Assert.Equal(95, lines.Length);

        var mapper = new IcyExpanseMapper(lines);
        Assert.Equal(5, mapper.Maps.Count);

        var actual = mapper.TotalStepsProduct();

        Assert.Equal(53528903680, actual);
    }

    [Fact]
    public void ReadTestData_Part2_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day10test.txt");
        Assert.Equal(25, lines.Length);

        var mapper = new IcyExpanseMapper(lines);
        Assert.Equal(3, mapper.Maps.Count);

        var actual = mapper.TotalSimultaneousStepsProduct();

        long expected = 21 * 16 * 34;
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Day10_Part2_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day10data.txt");
        Assert.Equal(95, lines.Length);

        var mapper = new IcyExpanseMapper(lines);
        Assert.Equal(5, mapper.Maps.Count);

        var actual = mapper.TotalSimultaneousStepsProduct();

        Assert.Equal(0, actual);
    }
}
