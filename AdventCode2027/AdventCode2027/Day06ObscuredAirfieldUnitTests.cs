using AdventCode2027.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AdventCode2027;

public class Day06ObscuredAirfieldUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day06test.txt");
        Assert.Equal(7, lines.Length);
    }

    [Fact]
    public void Day06_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day06data.txt");
        Assert.Equal(1577, lines.Length);
    }
}
