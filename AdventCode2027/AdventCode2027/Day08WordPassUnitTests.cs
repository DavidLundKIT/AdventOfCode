using AdventCode2027.Models;

namespace AdventCode2027;

public class Day08WordPassUnitTests
{
    //  Test
    private const string TestSeed = "abcde";
    //private const int TestPasswordStart = 60;
    private const int TestPasswordLength = 8;
    private const long TestPasswordStart = 60;
    //private const long TestPasswordLength = 8;

    //  Puzzle
    private const string PuzzleSeed = "cnksbfmp";
    //private const int PuzzlePasswordStart = 1315;
    private const int PuzzlePasswordLength = 16;
    private const long PuzzlePasswordStart = 1315;
    //private const long PuzzlePasswordLength = 16;

    private const long PasswordOffset = 100000000000000;
    [Fact]
    public void Day08WordPassTest_Part1_OK()
    {
        var wp = new WordPass();
        var actual = wp.GeneratePassword(TestSeed, TestPasswordStart, TestPasswordLength);
        Assert.Equal("dceacbed", actual);
    }

    [Fact]
    public void Day08_Part1_OK()
    {
        var wp = new WordPass();
        var actual = wp.GeneratePassword(PuzzleSeed, PuzzlePasswordStart, PuzzlePasswordLength);
        Assert.Equal("mfbscpmknbskmfbs", actual);
    }

    [Fact]
    public void Day08WordPassTest_Part2_OK()
    {
        var wp = new WordPass();
        long start = TestPasswordStart + PasswordOffset;
        var actual = wp.GeneratePassword(TestSeed, start, TestPasswordLength);
        Assert.Equal("edebcaac", actual);
    }

    [Fact]
    public void Day08_Part2_OK()
    {
        var wp = new WordPass();
        long start = PuzzlePasswordStart + PasswordOffset;
        var actual = wp.GeneratePassword(PuzzleSeed, start, PuzzlePasswordLength);
        Assert.Equal("kcpmmksbnkcpbfmb", actual);
    }
}
