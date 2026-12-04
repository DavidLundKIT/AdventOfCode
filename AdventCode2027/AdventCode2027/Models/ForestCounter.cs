namespace AdventCode2027.Models;

public class ForestCounter
{
    public Dictionary<Tree, char> Forest { get; set; } = new Dictionary<Tree, char>();
    public int MaxX { get; set; }
    public int MaxY { get; set; }
    public ForestCounter(string[] lines)
    {
        Forest.Clear();
        for (int y = 0; y < lines.Length; y++)
        {
            var line = lines[y];
            for (int x = 0; x < line.Length; x++)
            {
                if (line[x] == '#')
                {
                    Forest[new Tree(x, y)] = line[x];
                }
            }
        }

        MaxX = Forest.Keys.Max(p => p.x);
        MaxY = Forest.Keys.Max(p => p.y);
    }

    public int SquareForestCount()
    {
        int count = 0;
        foreach (var kvp in Forest)
        {
            count += CountForestSquaresForTree(kvp.Key);
        }
        return count;
    }

    public int CountForestSquaresForTree(Tree t)
    {
        int count = 0;
        var distToTrees = Forest.Keys.Where(p => p.x > t.x && p.y == t.y).Select(p => p.x - t.x).ToList();
        distToTrees.AddRange(Forest.Keys.Where(p => p.y > t.y && p.x == t.x).Select(p => p.y - t.y).ToList());
        foreach (var dist in distToTrees.Distinct())
        {
            if (Forest.ContainsKey(new Tree(t.x + dist, t.y)) && Forest.ContainsKey(new Tree(t.x, t.y + dist)) && Forest.ContainsKey(new Tree(t.x + dist, t.y + dist)))
            {
                count++;
            }
        }

        return count;
    }
}

public record Tree(int x, int y)
{
    public override string ToString()
    {
        return $"({x}, {y})";
    }
}