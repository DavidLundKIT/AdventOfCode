using AdventCode2027.Models;
using System.Diagnostics;

namespace AdventCode2027;

public class Day04PerilousPierUnitTests
{
    [Fact]
    public void BarCodesTest_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day04test01.txt");
        Assert.Equal(6, lines.Length);

        var pbc = new PierBarCodePrinter(lines);
        Assert.Equal(6, pbc.BarCodes.Count);
        Assert.Equal(lines.Length, pbc.BarCodes.Values.Sum());
        var actual = pbc.TotalInstructionCount();
        Assert.Equal(16, actual);
    }

    [Theory]
    [InlineData("rgbrgbrgbr", "rgb")]
    [InlineData("gbrgbrgbr", "gbr")]
    [InlineData("?rv", "vr")]
    //[InlineData("o??v???y", "ovyvo")]
    [InlineData("??bg?v??", "bvbg")]
    [InlineData("??b?????", "b")]
    [InlineData("???", "b")]
    //[InlineData("rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r", "b")]
    public void BarCodesTest_PatternMatcher_OK(string input, string expected)
    {
        var lines = new string[] { input };
        var pbc = new PierBarCodePrinter(lines);
        //var actual = pbc.FindRepeatingPattern(input);
        var actual = pbc.FindShortestPattern(input);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Day04_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day04data.txt");
        Assert.Equal(3999, lines.Length);
        var pbc = new PierBarCodePrinter(lines);
        Assert.Equal(1965, pbc.BarCodes.Count);
        Assert.Equal(lines.Length, pbc.BarCodes.Values.Sum());
        var actual = pbc.TotalInstructionCount();
        Assert.Equal(8078, actual);
    }

    [Fact]
    public void BarCodesTest_PatternMatcher2_OK()
    {
        string testInput = "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r";
        int expected = 16;
        var lines = new string[] { testInput };
        var pbc = new PierBarCodePrinter(lines);
        var actualPattern = pbc.FindShortestPattern(testInput);
        
        Assert.Equal(expected, actualPattern.Length);
    }

    [Fact]
    public void Day04_Part2_OK()
    {
        var line = Utils.ReadAllTextFromFile("Day04data.txt");
        line = line.Replace("\r\n", "");
        var pbc = new PierBarCodePrinter(new string[] { line });
        var actualPattern = pbc.FindShortestPattern(line);

        Assert.Equal(1857, actualPattern.Length);
    }
}
