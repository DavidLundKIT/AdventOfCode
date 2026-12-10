namespace AdventCode2027.Models;

public class LightMapper
{
    public Dictionary<int, HashSet<int>> LightsDict { get; set; } = new Dictionary<int, HashSet<int>>();
    public int[,] LightMap { get; set; } = new int[0, 0];

    public LightMapper(string[] lines)
    {
        LightsDict = new Dictionary<int, HashSet<int>>();
        foreach (var line in lines)
        {
            var parts = line.Split(new char[] { '-', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 1; i < parts.Length; i++)
            {
                AddLight(parts[0], parts[i]);
            }
        }
    }

    private void AddLight(string sKey, string sNode)
    {
        int key = int.Parse(sKey);
        int node = int.Parse(sNode);

        if (!LightsDict.ContainsKey(key))
        {
            LightsDict[key] = new HashSet<int>();
        }
        LightsDict[key].Add(node);

        if (!LightsDict.ContainsKey(node))
        {
            LightsDict[node] = new HashSet<int>();
        }
        LightsDict[node].Add(key);
    }

    public KeyValuePair<int, HashSet<int>>[] GetLightCorners()
    {
        return LightsDict.Where(l => l.Value.Count == 2).ToArray();
    }

    public KeyValuePair<int, HashSet<int>>[] GetLightEdges()
    {
        return LightsDict.Where(l => l.Value.Count == 3).ToArray();
    }

    public KeyValuePair<int, HashSet<int>>[] GetLightInsides()
    {
        return LightsDict.Where(l => l.Value.Count == 4).ToArray();
    }

    public void BuildMap()
    {
        LightMap = ToGrid(LightsDict);
    }

    /*
     * After failing in my own attempts to transform the points into a grid, I asked Codex the following:
     * In a c# program, I have a Dictionary<int, Hashset<int>> that contains the points in a quadralateral on a grid. 
     * Each dictionary key is a point on the grid. The Hashset are the points next the key.     
     * This means corner dictionary entries are connected to 2 other points, 
     * the edge points are connected to 3 other points and interior points are connected to 4 other points. 
     * I need to transform this dictionary of points and their connections to create the square map. 
     * How should I do this?     
    */
    public int[,] ToGrid(Dictionary<int, HashSet<int>> graph)
    {
        if (graph.Count == 0)
            throw new ArgumentException("The graph is empty.");

        // Check that every connection is valid and reciprocal.
        foreach (var (id, neighbors) in graph)
        {
            if (neighbors.Count < 2 || neighbors.Count > 4)
                throw new ArgumentException("This is not a rectangular grid graph.");

            foreach (var neighbor in neighbors)
            {
                if (!graph.TryGetValue(neighbor, out var otherNeighbors) ||
                    !otherNeighbors.Contains(id))
                {
                    throw new ArgumentException("Connections must be reciprocal.");
                }
            }
        }

        var corners = graph
            .Where(entry => entry.Value.Count == 2)
            .Select(entry => entry.Key)
            .ToList();

        if (corners.Count != 4)
            throw new ArgumentException("Expected exactly four corners.");

        // Choose a corner A, its opposite corner D, and the two other corners B and C.
        int a = corners[0];
        var distA = Distances(graph, a);

        int d = corners
            .Where(id => id != a)
            .OrderByDescending(id => distA[id])
            .First();

        var otherCorners = corners
            .Where(id => id != a && id != d)
            .ToArray();

        int b = otherCorners[0];
        int c = otherCorners[1];

        var distB = Distances(graph, b);
        var distC = Distances(graph, c);

        int widthSteps = distA[b];
        int heightSteps = distA[c];
        int width = widthSteps + 1;
        int height = heightSteps + 1;

        var grid = new int[height, width];
        var occupied = new bool[height, width];

        foreach (int id in graph.Keys)
        {
            // For each point:
            // distA = x + y
            // distB = widthSteps - x + y
            // distC = x + heightSteps - y
            int xNumerator = distA[id] - distB[id] + widthSteps;
            int yNumerator = distA[id] - distC[id] + heightSteps;

            if (xNumerator % 2 != 0 || yNumerator % 2 != 0)
                throw new ArgumentException("The graph does not map to a rectangular grid.");

            int x = xNumerator / 2;
            int y = yNumerator / 2;

            if (x < 0 || x >= width || y < 0 || y >= height || occupied[y, x])
                throw new ArgumentException("The graph does not map to a rectangular grid.");

            grid[y, x] = id;
            occupied[y, x] = true;
        }

        if (graph.Count != width * height)
            throw new ArgumentException("The graph is missing grid points.");

        // Check that each point connects to exactly its immediate grid neighbors.
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int id = grid[y, x];
                int expectedDegree = 0;

                void CheckNeighbor(int nx, int ny)
                {
                    expectedDegree++;
                    if (!graph[id].Contains(grid[ny, nx]))
                        throw new ArgumentException("The graph is missing a grid connection.");
                }

                if (x > 0) CheckNeighbor(x - 1, y);
                if (x + 1 < width) CheckNeighbor(x + 1, y);
                if (y > 0) CheckNeighbor(x, y - 1);
                if (y + 1 < height) CheckNeighbor(x, y + 1);

                if (graph[id].Count != expectedDegree)
                    throw new ArgumentException("The graph has an unexpected connection.");
            }
        }

        return grid; // Access as grid[y, x]
    }

    public Dictionary<int, int> Distances(Dictionary<int, HashSet<int>> graph, int start)
    {
        var distances = new Dictionary<int, int> { [start] = 0 };
        var queue = new Queue<int>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            foreach (int neighbor in graph[current])
            {
                if (distances.ContainsKey(neighbor))
                    continue;

                distances[neighbor] = distances[current] + 1;
                queue.Enqueue(neighbor);
            }
        }

        if (distances.Count != graph.Count)
            throw new ArgumentException("The graph is disconnected.");

        return distances;
    }
}

public record Light(int x, int y);
