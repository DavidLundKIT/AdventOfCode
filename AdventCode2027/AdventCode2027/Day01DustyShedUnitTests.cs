using AdventCode2027.Models;

namespace AdventCode2027;

public class Day01DustyShedUnitTests
{
    [Fact]
    public async Task DustyShedTestRead_OK()
    {
        var lines = Utils.ReadIntsFromFile("Day01test.txt");
        Assert.NotNull(lines);
        Assert.NotEmpty(lines);
        Assert.Equal(21, lines.Count);

        var inventory = new DustyShedInventory(lines);
        Assert.Equal(21, inventory.Dict.Values.Sum());
        int result = inventory.GetMaxProductOfTopN(3);
        Assert.Equal(186276, result);
    }

    [Fact]
    public async Task DustyShedPart1_OK()
    {
        var lines = Utils.ReadIntsFromFile("Day01data.txt");
        Assert.NotNull(lines);
        Assert.NotEmpty(lines);
        Assert.Equal(2012, lines.Count);

        var inventory = new DustyShedInventory(lines);
        Assert.Equal(2012, inventory.Dict.Values.Sum());
        int result = inventory.GetMaxProductOfTopN(3);
        Assert.Equal(112105312, result);
    }

    [Fact]
    public async Task DustyShedTestLowest_OK()
    {
        var lines = Utils.ReadIntsFromFile("Day01test.txt");
        Assert.NotNull(lines);
        Assert.NotEmpty(lines);
        Assert.Equal(21, lines.Count);

        var inventory = new DustyShedInventory(lines);
        Assert.Equal(21, inventory.Dict.Values.Sum());
        int result = inventory.GetMinProductOfTopN(3);
        Assert.Equal(193050, result);
    }

    [Fact]
    public async Task DustyShedPart2_OK()
    {
        var lines = Utils.ReadIntsFromFile("Day01data.txt");
        Assert.NotNull(lines);
        Assert.NotEmpty(lines);
        Assert.Equal(2012, lines.Count);

        var inventory = new DustyShedInventory(lines);
        Assert.Equal(2012, inventory.Dict.Values.Sum());
        int result = inventory.GetMinProductOfTopN(3);
        Assert.Equal(142554384, result);
    }
}

