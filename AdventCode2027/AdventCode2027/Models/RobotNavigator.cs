using System;
using System.Collections.Generic;
using System.Text;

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
}
