using AdventCode2027.Models;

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
    }

    [Theory]
    [InlineData("rgbrgbrgbr", "rgb")]
    [InlineData("gbrgbrgbr", "gbr")]
    [InlineData("?rv", "vr")]
    [InlineData("o??v???y", "ovyvo")]
    [InlineData("??bg?v??", "bvbg")]
    [InlineData("??b?????", "b")]
    [InlineData("???", "b")]
    public void BarCodesTest_PatternMatcher_OK(string input, string expected)
    {
        var lines = new string[] { input };
        var pbc = new PierBarCodePrinter(lines);
        var actual = pbc.FindRepeatingPattern(input);
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData("rgbrgbrgbr", "rgb")]
    [InlineData("gbrgbrgbr", "gbr")]
    [InlineData("?rv", "vr")]
    [InlineData("o??v???y", "ovyvo")]
    [InlineData("??bg?v??", "bvbg")]
    [InlineData("??b?????", "b")]
    [InlineData("???", "b")]
    public void BarCodesTest_IsValidCodePattern_OK(string input, string pattern)
    {
        var lines = new string[] { input };
        var pbc = new PierBarCodePrinter(lines);
        var actual = pbc.IsValidBarCodePattern(input, pattern);
        Assert.True(actual);
    }
    [Fact]
    public void Day04_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day04data.txt");
        Assert.Equal(3999, lines.Length);
        var pbc = new PierBarCodePrinter(lines);
        Assert.Equal(1965, pbc.BarCodes.Count);
        Assert.Equal(lines.Length, pbc.BarCodes.Values.Sum());
    }
}
