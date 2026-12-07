namespace AdventCode2027;

public class Day05RhythmicFactoryUnitTests
{
    public const string TestMicrowaveKeys = "[9] [*9] [/2] [1->9] [oct] [bksp]";
    public const string RealMicrowaveKeys = "[1->9] [oct] [*9] [3] [0->9] [bksp] [/2] [*8] [7]";

    [Theory]
    [InlineData(0, 0, 9)]
    [InlineData(0, 1, 19)]
    [InlineData(1, 0, 0)]
    [InlineData(1, 5, 45)]
    [InlineData(2, 5, 2)]
    [InlineData(2, 0, 0)]
    [InlineData(3, 0, 0)]
    [InlineData(3, 1, 9)]
    [InlineData(3, 101, 909)]
    [InlineData(4, 123, 173)]
    [InlineData(4, 173, 255)]
    [InlineData(5, 123, 12)]
    [InlineData(5, 12, 1)]
    [InlineData(5, 1, 0)]
    public void PressTheButton_OK(int button, int inDisplay, int expectedOutput)
    {
        var microwave = new Models.ElfMicrowave(TestMicrowaveKeys);
        int output = microwave.PressButton(button, inDisplay);
        Assert.Equal(expectedOutput, output);
    }

    [Fact]
    public void Combos3Test_OK()
    {
        var microwave = new Models.ElfMicrowave(TestMicrowaveKeys);

        int actual = microwave.ListOf1to3ClickCombinations();
        Assert.Equal(4268, actual);
    }

    [Fact]
    public void Day05_Part1_OK()
    {
        var microwave = new Models.ElfMicrowave(RealMicrowaveKeys);

        int actual = microwave.ListOf1to3ClickCombinations();
        Assert.Equal(27409, actual);
    }


    [Fact]
    public void CombosUpto4Digits_OK()
    {
        var microwave = new Models.ElfMicrowave(TestMicrowaveKeys);

        int actual = microwave.ListOfCombinationsUpto4Digits();
        Assert.Equal(35332647, actual);
    }

    [Fact]
    public void Day05_Part2_OK()
    {
        var microwave = new Models.ElfMicrowave(RealMicrowaveKeys);

        int actual = microwave.ListOfCombinationsUpto4Digits();
        Assert.Equal(40426197, actual);
    }
}
