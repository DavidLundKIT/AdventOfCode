using AdventCode2027.Models;

namespace AdventCode2027;

public class Day06ObscuredAirfieldUnitTests
{
    [Fact]
    public void ReadTestData_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day06test.txt");
        Assert.Equal(7, lines.Length);

        var lightMapper = new LightMapper(lines);
        Assert.Equal(9, lightMapper.LightsDict.Count);

        var corners = lightMapper.GetLightCorners();
        Assert.Equal(4, corners.Length);
        var edges = lightMapper.GetLightEdges();
        Assert.Equal(4, edges.Length);
        var insides = lightMapper.GetLightInsides();
        //Assert.Equal(1, insides.Length);

        lightMapper.BuildMap();
        int width = lightMapper.LightMap.GetLength(0);
        int height = lightMapper.LightMap.GetLength(1);
    }

    [Fact]
    public void Day06_Part1_OK()
    {
        var lines = Utils.ReadLinesFromFile("Day06data.txt");
        Assert.Equal(1577, lines.Length);

        var lightMapper = new LightMapper(lines);
        Assert.Equal(1681, lightMapper.LightsDict.Count);

        var corners = lightMapper.GetLightCorners();
        Assert.Equal(4, corners.Length);
        var edges = lightMapper.GetLightEdges();
        Assert.Equal(156, edges.Length);
        var insides = lightMapper.GetLightInsides();
        Assert.Equal(1521, insides.Length);

        lightMapper.BuildMap();
        int width = lightMapper.LightMap.GetLength(0);
        int height = lightMapper.LightMap.GetLength(1);
        int actual = lightMapper.LightMap[width/2, height / 2];
        Assert.Equal(1009, actual);
    }

    /*
     * Part 2 was performed by looking in VSStudio 2026 debugger at my map. 
     * It was easy to find points 1, 2, 3, and 2026. First time I used search in the local window.
     * It was a simple transform for my points and I applyied it to 2026. 
     * Perhaps I will actual write code for it someday.
     */
}
