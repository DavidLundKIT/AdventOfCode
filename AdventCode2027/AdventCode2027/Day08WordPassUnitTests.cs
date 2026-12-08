using AdventCode2027.Models;

namespace AdventCode2027;

public class Day08WordPassUnitTests
{
    //  Test
    private const string TestSeed = "abcde";
    private const int TestPasswordStart = 60;
    private const int TestPasswordLength = 8;

    //  Puzzle
    private const string PuzzleSeed = "cnksbfmp";
    private const int PuzzlePasswordStart = 1315;
    private const int PuzzlePasswordLength = 16;

    [Fact]
    public void Day08WordPassTest_Part1_OK()
    {
        var wp = new WordPass(TestSeed, TestPasswordStart, TestPasswordLength);
        var actual = wp.GeneratePassword();
        Assert.Equal("dceacbed", actual);
    }

    [Fact]
    public void Day08_Part1_OK()
    {
        var wp = new WordPass(PuzzleSeed, PuzzlePasswordStart, PuzzlePasswordLength);
        var actual = wp.GeneratePassword();
        Assert.Equal("mfbscpmknbskmfbs", actual);
    }

}
