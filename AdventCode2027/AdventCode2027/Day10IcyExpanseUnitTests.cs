using AdventCode2027.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventCode2027;

public class Day10IcyExpanseUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day10test.txt");
        Assert.Equal(25, lines.Length);
    }

    [Fact]
    public void Day10_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day10data.txt");
        Assert.Equal(95, lines.Length);
    }
}
