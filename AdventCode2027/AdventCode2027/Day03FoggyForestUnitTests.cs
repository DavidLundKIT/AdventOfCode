using AdventCode2027.Models;

namespace AdventCode2027;

public class Day03FoggyForestUnitTests
{
    [Theory]
    [InlineData("Day03test01.txt", 1)]
    public void ReadInForestMap_AndCount_OK(string fileName, int expected)
    {
        var lines = Utils.ReadLinesFromFile(fileName);
        var fc = new ForestCounter(lines);
        var actual = fc.SquareForestCount();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Day03_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day03data.txt");
        var fc = new ForestCounter(lines);
        var actual = fc.SquareForestCount();

        Assert.Equal(392, actual);
    }

    [Theory]
    [InlineData("Day03test01.txt", 1)]
    [InlineData("Day03test02.txt", 1)]
    [InlineData("Day03test03.txt", 1)]
    [InlineData("Day03test04.txt", 1)]
    public void ReadInForestMap_AndCountAllSquares_OK(string fileName, int expected)
    {
        var lines = Utils.ReadLinesFromFile(fileName);
        var fc = new ForestCounter(lines);
        var actual = fc.AllSquaresForestCount();

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Day03_Part2_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day03data.txt");
        var fc = new ForestCounter(lines);
        var actual = fc.AllSquaresForestCount();

        Assert.Equal(1976, actual);
    }
}
