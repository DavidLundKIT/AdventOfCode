using System.Diagnostics;

namespace AdventCode2027.Models;

public class IcyExpanseMapper
{
    public List<List<string>> Maps { get; set; }

    public IcyExpanseMapper(string[] lines)
    {
        Maps = new List<List<string>>();

        List<string> map = new List<string>();
        bool start = true;
        foreach (var line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                if (start)
                {
                    map = new List<string>();
                    Maps.Add(map);
                    start = false;
                }
                map.Add(line);
            }
            else
            {
                start = true;
            }

        }
    }

    public long TotalStepsProduct()
    {
        long total = 1;

        foreach(var map in Maps)
        {
            long temp = RobotNavigator.SumNearestEndDistances(map);
            total *= temp;
        }

        return total;
    }

    public long TotalSimultaneousStepsProduct()
    {
        long total = 1;

        foreach (var map in Maps)
        {
            Debug.WriteLine("Start map: {0}", DateTime.Now);
            var temp = RobotNavigator.FindMinimumSimultaneousSteps(map);
            Debug.WriteLine("For this map, Steps: {0}", temp);
            total *= temp;
        }

        return total;
    }
}

public class RobotNavigator
{
    /*
     * This was the Codex prompt to get this function.
     * Using C# I need a function to find the shortest path for on a map. 
     * The map is given as an List<string> where '#' is a wall, '.' is a path, 
     * '@' is the start location and 'S' is the end location. There are
     * multiple start locations and stop locations. Movement is not allowed 
     * diagonally, only up, down, left, and right. 
     * I need to find the sum of the least number of steps of from each of 
     * the start points to its nearest reachable end location.
        An Example map looks like this:

        ###################
        #@#...#@....#@....#
        #.#.#.#.###.#.#####
        #...#.#.#.#.#.#...#
        #.#####.#.#.#.#.#.#
        #....S#...#S#...#S#
        ###################

        This map contains three '@' and three 'S'. The fewest steps required forall three '@' to '' paths is 28

        The leftmost '@' can move to a 'S' in 8 steps: DDDDRRRR
        The middle '@' can move to a 'S' in 8 steps: RRRRDDDD
        The last '@' can move to a 'S' in 12 steps: DDDDRRUURRDD

        Please create this function.

     */
    /// <summary>
    /// Returns the sum, for every '@' cell, of its shortest distance to any reachable 'S' cell.
    /// A step is one move up, down, left, or right. If a start cannot reach an end, throws
    /// <see cref="InvalidOperationException"/>.
    /// </summary>
    public static long SumNearestEndDistances(IReadOnlyList<string> map)
    {
        ArgumentNullException.ThrowIfNull(map);

        if (map.Count == 0)
        {
            throw new ArgumentException("The map must contain at least one row.", nameof(map));
        }

        int rowCount = map.Count;
        int columnCount = map[0]?.Length
            ?? throw new ArgumentException("Map rows cannot be null.", nameof(map));

        if (columnCount == 0)
        {
            throw new ArgumentException("Map rows cannot be empty.", nameof(map));
        }

        var distances = new int[rowCount, columnCount];
        for (int row = 0; row < rowCount; row++)
        {
            string line = map[row]
                ?? throw new ArgumentException("Map rows cannot be null.", nameof(map));

            if (line.Length != columnCount)
            {
                throw new ArgumentException("All map rows must have the same length.", nameof(map));
            }

            for (int column = 0; column < columnCount; column++)
            {
                char cell = line[column];
                if (cell is not ('#' or '.' or '@' or 'S'))
                {
                    throw new ArgumentException($"Unsupported map character '{cell}'.", nameof(map));
                }

                distances[row, column] = -1;
            }
        }

        // Starting the BFS at every end makes each cell's distance its distance to
        // the nearest reachable end.
        var queue = new Queue<(int Row, int Column)>();
        for (int row = 0; row < rowCount; row++)
        {
            for (int column = 0; column < columnCount; column++)
            {
                if (map[row][column] == 'S')
                {
                    distances[row, column] = 0;
                    queue.Enqueue((row, column));
                }
            }
        }

        int[] rowOffsets = [-1, 1, 0, 0];
        int[] columnOffsets = [0, 0, -1, 1];

        while (queue.Count > 0)
        {
            var (row, column) = queue.Dequeue();

            for (int direction = 0; direction < rowOffsets.Length; direction++)
            {
                int nextRow = row + rowOffsets[direction];
                int nextColumn = column + columnOffsets[direction];

                if (nextRow < 0 || nextRow >= rowCount ||
                    nextColumn < 0 || nextColumn >= columnCount ||
                    map[nextRow][nextColumn] == '#' ||
                    distances[nextRow, nextColumn] >= 0)
                {
                    continue;
                }

                distances[nextRow, nextColumn] = distances[row, column] + 1;
                queue.Enqueue((nextRow, nextColumn));
            }
        }

        long totalDistance = 0;
        for (int row = 0; row < rowCount; row++)
        {
            for (int column = 0; column < columnCount; column++)
            {
                if (map[row][column] != '@')
                {
                    continue;
                }

                if (distances[row, column] < 0)
                {
                    throw new InvalidOperationException(
                        $"Start at row {row}, column {column} cannot reach any end.");
                }

                totalDistance += distances[row, column];
            }
        }

        return totalDistance;
    }

    /*
    Prompt for part 2 - Doesn't work for real data.
    Now I need a method that will evaluate the minimum number of steps to move all '@' to 
    the end loacations 'S' at the same time.
    
    Each down, up, left, or right step is done by each '@'. If a specific '@' cannot move 
    it stands still. Note that an '@' that has reached an 'S' is still subject to instructions, 
    so it might leave. Thus the solution is found when all of the '@' are in their 'S' at the same time.

    The example for this map:

    ###################
    #@#...#@....#@....#
    #.#.#.#.###.#.#####
    #...#.#.#.#.#.#...#
    #.#####.#.#.#.#.#.#
    #....S#...#S#...#S#
    ###################

    The result is 21 step instructions: RRRRDLLLLDDDDRRUURRDD

    Please place the new method in class RobotNavigator, preserving the previous mothod also.

    */

    /// <summary>
    /// Finds the minimum number of shared instructions needed to place every '@' on an
    /// 'S' at the same time. Each instruction moves all starts in that direction; a
    /// start stays in place when the destination is a wall or outside the map.
    /// </summary>
    public static int FindMinimumSimultaneousSteps(IReadOnlyList<string> map)
    {
        ArgumentNullException.ThrowIfNull(map);

        if (map.Count == 0)
        {
            throw new ArgumentException("The map must contain at least one row.", nameof(map));
        }

        int rowCount = map.Count;
        int columnCount = map[0]?.Length
            ?? throw new ArgumentException("Map rows cannot be null.", nameof(map));

        if (columnCount == 0)
        {
            throw new ArgumentException("Map rows cannot be empty.", nameof(map));
        }

        var startPositions = new List<int>();
        bool hasEnd = false;

        for (int row = 0; row < rowCount; row++)
        {
            string line = map[row]
                ?? throw new ArgumentException("Map rows cannot be null.", nameof(map));

            if (line.Length != columnCount)
            {
                throw new ArgumentException("All map rows must have the same length.", nameof(map));
            }

            for (int column = 0; column < columnCount; column++)
            {
                char cell = line[column];
                if (cell is not ('#' or '.' or '@' or 'S'))
                {
                    throw new ArgumentException($"Unsupported map character '{cell}'.", nameof(map));
                }

                if (cell == '@')
                {
                    startPositions.Add(row * columnCount + column);
                }
                else if (cell == 'S')
                {
                    hasEnd = true;
                }
            }
        }

        if (startPositions.Count == 0)
        {
            return 0;
        }

        if (!hasEnd)
        {
            throw new InvalidOperationException("The map has starts but no end locations.");
        }

        // Sorting makes configurations independent of which start is considered first.
        var initialPositions = startPositions.ToArray();
        Array.Sort(initialPositions);
        string initialKey = GetConfigurationKey(initialPositions);

        // These offsets apply directions in R, D, L, U order.
        int[] rowOffsets = [0, 1, 0, -1];
        int[] columnOffsets = [1, 0, -1, 0];

        var queue = new Queue<(int[] Positions, int Steps)>();
        var visited = new HashSet<string> { initialKey };
        queue.Enqueue((initialPositions, 0));

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            for (int direction = 0; direction < rowOffsets.Length; direction++)
            {
                var nextPositions = new int[current.Positions.Length];

                for (int i = 0; i < current.Positions.Length; i++)
                {
                    int row = current.Positions[i] / columnCount;
                    int column = current.Positions[i] % columnCount;
                    int nextRow = row + rowOffsets[direction];
                    int nextColumn = column + columnOffsets[direction];

                    if (nextRow >= 0 && nextRow < rowCount &&
                        nextColumn >= 0 && nextColumn < columnCount &&
                        map[nextRow][nextColumn] != '#')
                    {
                        nextPositions[i] = nextRow * columnCount + nextColumn;
                    }
                    else
                    {
                        nextPositions[i] = current.Positions[i];
                    }
                }

                Array.Sort(nextPositions);
                string nextKey = GetConfigurationKey(nextPositions);
                if (!visited.Add(nextKey))
                {
                    continue;
                }

                if (nextPositions.All(position => map[position / columnCount][position % columnCount] == 'S'))
                {
                    return current.Steps + 1;
                }

                queue.Enqueue((nextPositions, current.Steps + 1));
            }
        }

        throw new InvalidOperationException(
            "No shared instruction sequence can place every start on an end location at the same time.");
    }

    private static string GetConfigurationKey(int[] positions) => string.Join(",", positions);
}
