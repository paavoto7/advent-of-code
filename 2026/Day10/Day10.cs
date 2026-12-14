using System.Diagnostics.CodeAnalysis;
using Utils;

namespace AoC2026.Day10;

// Day 10: Icy Expanse
// Approach:
//  - Simply put: BFS for part 1, A* for part 2.
//  - Part 1: For each robot, find the shortest path with bog-standard BFS.
//  - Part 2: Here each robot needs to move simultaneously to same direction,
//    so I used A*. The heuristic is the largest of robots' shortest distances
//    to a shelter, which is calculated upfront with part 1 BFS per cell.
// Complexity: Part 1: O(G × (V + k × V))
// Part 2: O(V^2) for population (runs the BFS), O(S * log S),
//         total O(G * (V^2 + S * log S))
// (where G = grids, V = cells per grid, k = robots, S = reachable robot configurations)

/// <summary>
/// Solution for Advent of Code 2026 day 10.
/// </summary>
public sealed class Solution : Solution<string[], long>
{
    private const char Robot = '@';
    private const char Shelter = 'S';
    private const char Crystal = '#';

    private static readonly (int Row, int Col)[] _directions =
    [
        (-1, 0), (0, 1), (1, 0), (0, -1)
    ];

    private readonly record struct Position(int Row, int Col);

    private static int FindShelter(ReadOnlySpan<char[]> grid, int row, int col)
    {
        HashSet<Position> visited = [];
        Queue<(Position, int dist)> queue = [];

        queue.Enqueue((new(row, col), 0));
        visited.Add(new(row, col));
        while (queue.Count > 0)
        {
            var (coord, dist) = queue.Dequeue();

            if (grid[coord.Row][coord.Col] == Shelter)
                return dist;

            foreach (var (Row, Col) in _directions)
            {
                int newRow = coord.Row + Row;
                int newCol = coord.Col + Col;

                if (grid[newRow][newCol] == Crystal)
                    continue;

                var newCoord = new Position(newRow, newCol);
                if (visited.Add(newCoord))
                    queue.Enqueue((newCoord, dist + 1));
            }
        }
        return 0;
    }

    private static List<char[][]> BuildGrids(string[] input)
    {
        List<char[][]> grids = [];

        int lastEmptyLine = 0;
        for (int i = 0; i < input.Length; ++i)
        {
            if (string.IsNullOrEmpty(input[i]))
            {
                grids.Add(Parser.ConvertTo2DArray<char>(input.AsSpan()[lastEmptyLine..i], string.Empty));
                lastEmptyLine = i + 1;
            }
        }
        grids.Add(Parser.ConvertTo2DArray<char>(input.AsSpan()[lastEmptyLine..], string.Empty));

        return grids;
    }

    protected override long Part1(string[] input)
    {
        var grids = BuildGrids(input);

        if (PrintDebug)
            Printer.WriteToConsole(grids);

        long result = 1;
        foreach (var grid in grids)
        {
            int roadsToShelter = 0;
            for (int i = 1; i < grid.Length - 1; ++i)
            {
                for (int j = 1; j < grid[i].Length - 1; ++j)
                {
                    if (grid[i][j] == Robot)
                    {
                        roadsToShelter += FindShelter(grid, i, j);
                    }
                }
            }
            result *= roadsToShelter;
        }

        return result;
    }

    private class ArrayEqualityComparer<T> : IEqualityComparer<T[]>
    {
        public bool Equals(T[]? x, T[]? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null || y is null) return false;
            return x.AsSpan().SequenceEqual(y.AsSpan());
        }

        public int GetHashCode([DisallowNull] T[] obj)
        {
            var hash = new HashCode();
            foreach (var item in obj)
                hash.Add(item);
            return hash.ToHashCode();
        }
    }

    private static int FindShelterUniformMove(ReadOnlySpan<char[]> grid, Position[] robots, ReadOnlySpan<int[]> dists)
    {
        HashSet<Position[]> visited = [with(new ArrayEqualityComparer<Position>())];
        PriorityQueue<(Position[] robots, int dist), int> pQueue = new();

        pQueue.Enqueue((robots, 0), 0);
        while (pQueue.Count > 0)
        {
            var turn = pQueue.Dequeue();

            bool all = true;
            foreach (var (row, col) in turn.robots)
            {
                if (grid[row][col] != Shelter)
                    all = false;
            }
            if (all) return turn.dist;

            if (!visited.Add(turn.robots))
                continue;

            foreach (var (Row, Col) in _directions)
            {
                var newRobots = new Position[turn.robots.Length];
                int leastToShelter = 0;
                for (int i = 0; i < newRobots.Length; ++i)
                {
                    var robot = turn.robots[i];
                    int newRow = robot.Row + Row;
                    int newCol = robot.Col + Col;

                    int toShelter;
                    if (grid[newRow][newCol] != Crystal)
                    {
                        toShelter = dists[newRow][newCol];
                        newRobots[i] = new(newRow, newCol);
                    }
                    else
                    {
                        toShelter = dists[robot.Row][robot.Col];
                        newRobots[i] = robot;
                    }

                    if (toShelter > leastToShelter)
                        leastToShelter = toShelter;
                }
                
                pQueue.Enqueue((newRobots, turn.dist + 1), turn.dist + 1 + leastToShelter);
            }
        }
        return 0;
    }

    private static void PopulateDistances(ReadOnlySpan<char[]> grid, int[][] dists)
    {
        for (int i = 0 ; i < grid.Length; ++i)
        {
            int[] row = new int[grid[i].Length];
            for (var j = 0 ; j < grid[i].Length; ++j)
            {
                if (grid[i][j] != Crystal)
                {
                    // Runs a full BFS for all non-crystal nodes, which is quite heavy
                    row[j] = FindShelter(grid, i, j);
                }
            }
            dists[i] = row;
        }
    }

    protected override long Part2(string[] input)
    {
        long result = 1;
        foreach (var grid in BuildGrids(input))
        {
            int[][] distsToShelter = new int[grid.Length][];
            PopulateDistances(grid, distsToShelter);

            List<Position> robots = [];
            for (int i = 1; i < grid.Length - 1; ++i)
            {
                for (int j = 1; j < grid[i].Length - 1; ++j)
                {
                    if (grid[i][j] == Robot)
                    {
                        robots.Add(new(i, j));
                    }
                }
            }

            result *= FindShelterUniformMove(grid, [.. robots], distsToShelter); ;
        }

        return result;
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
