namespace AdventCode2027.Models;

public class ForestCounter
{
    public Dictionary<Tree, char> Forest { get; set; } = new Dictionary<Tree, char>();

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

    public int AllSquaresForestCount()
    {
        HashSet<Tree> trees = new HashSet<Tree>(Forest.Keys);
        var treeSquares = FindAllSquares(trees).ToList();
        int count = treeSquares.Count;
        return count;
    }

    public IEnumerable<Tree[]> FindAllSquares(HashSet<Tree> trees)
    {
        var treeArr = trees.ToArray();
        var seen = new HashSet<string>();

        for (int i = 0; i < treeArr.Length; i++)
        {
            for (int j = i + 1; j < treeArr.Length; j++)
            {
                var a = treeArr[i];
                var b = treeArr[j];

                int dx = b.x - a.x;
                int dy = b.y - a.y;

                if (dx == 0 && dy == 0)
                    continue;

                // First orientation
                var c1 = new Tree(a.x - dy, a.y + dx);
                var d1 = new Tree(b.x - dy, b.y + dx);

                if (trees.Contains(c1) && trees.Contains(d1))
                {
                    var square = Canonical(a, b, c1, d1);
                    if (seen.Add(square.Key))
                        yield return square.Points;
                }

                // Second orientation
                var c2 = new Tree(a.x + dy, a.y - dx);
                var d2 = new Tree(b.x + dy, b.y - dx);

                if (trees.Contains(c2) && trees.Contains(d2))
                {
                    var square = Canonical(a, b, c2, d2);
                    if (seen.Add(square.Key))
                        yield return square.Points;
                }
            }
        }
    }

    private static (string Key, Tree[] Points) Canonical(params Tree[] points)
    {
        var ordered = points
            .OrderBy(p => p.x)
            .ThenBy(p => p.y)
            .ToArray();

        var key = string.Join(";",
            ordered.Select(p => $"{p.x},{p.y}"));

        return (key, ordered);
    }
}

public record Tree(int x, int y)
{
    public override string ToString()
    {
        return $"({x}, {y})";
    }
}