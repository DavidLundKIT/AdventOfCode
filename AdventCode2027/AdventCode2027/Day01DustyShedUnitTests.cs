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

        Dictionary<int, int> dict = new Dictionary<int, int>();
        foreach (var line in lines)
        {
            if (!dict.ContainsKey(line))
            {
                dict.Add(line, 1);
            }
            else
            {
                dict[line]++;
            }
        }
        Assert.Equal(21, dict.Values.Sum());
        var maxValues= dict.ToArray().OrderByDescending(x => x.Value).Take(3).ToArray();
        Assert.NotEmpty(maxValues);
        int result = 1;
        foreach (var item in maxValues)
        {
            result *= item.Key;
        }
        Assert.Equal(186276, result);
    }

    [Fact]
    public async Task DustyShedPart1_OK()
    {
        var lines = Utils.ReadIntsFromFile("Day01data.txt");
        Assert.NotNull(lines);
        Assert.NotEmpty(lines);
        Assert.Equal(2012, lines.Count);

        Dictionary<int, int> dict = new Dictionary<int, int>();
        foreach (var line in lines)
        {
            if (!dict.ContainsKey(line))
            {
                dict.Add(line, 1);
            }
            else
            {
                dict[line]++;
            }
        }
        Assert.Equal(2012, dict.Values.Sum());
        var maxValues = dict.ToArray().OrderByDescending(x => x.Value).Take(3).ToArray();
        Assert.NotEmpty(maxValues);
        int result = 1;
        foreach (var item in maxValues)
        {
            result *= item.Key;
        }
        Assert.Equal(112105312, result);
    }

    [Fact]
    public async Task DustyShedTestLowest_OK()
    {
        var lines = Utils.ReadIntsFromFile("Day01test.txt");
        Assert.NotNull(lines);
        Assert.NotEmpty(lines);
        Assert.Equal(21, lines.Count);

        Dictionary<int, int> dict = new Dictionary<int, int>();
        foreach (var line in lines)
        {
            if (!dict.ContainsKey(line))
            {
                dict.Add(line, 1);
            }
            else
            {
                dict[line]++;
            }
        }
        Assert.Equal(21, dict.Values.Sum());
        var maxValues = dict.ToArray().OrderBy(x => x.Value).Take(3).ToArray();
        Assert.NotEmpty(maxValues);
        int result = 1;
        foreach (var item in maxValues)
        {
            result *= item.Key;
        }
        Assert.Equal(193050, result);
    }


    [Fact]
    public async Task DustyShedPart2_OK()
    {
        var lines = Utils.ReadIntsFromFile("Day01data.txt");
        Assert.NotNull(lines);
        Assert.NotEmpty(lines);
        Assert.Equal(2012, lines.Count);

        Dictionary<int, int> dict = new Dictionary<int, int>();
        foreach (var line in lines)
        {
            if (!dict.ContainsKey(line))
            {
                dict.Add(line, 1);
            }
            else
            {
                dict[line]++;
            }
        }
        Assert.Equal(2012, dict.Values.Sum());
        var maxValues = dict.ToArray().OrderBy(x => x.Value).Take(3).ToArray();
        Assert.NotEmpty(maxValues);
        int result = 1;
        foreach (var item in maxValues)
        {
            result *= item.Key;
        }
        Assert.Equal(142554384, result);
    }
}
