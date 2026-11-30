using AdventCode2027.Models;

namespace AdventCode2027;

public class UnitGen
{
    [Fact]
    public void TestSimpleReadLines_OK()
    {
        var lines = Utils.ReadLinesFromFile("Data00.txt");
        Assert.NotNull(lines);
        Assert.NotEmpty(lines);
        Assert.Equal("I am here!", lines[0]);
    }
}
