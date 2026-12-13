using System.Runtime.InteropServices;
using Utils;

namespace AoC2026.Day06;

// I will provide documentation as soon as I have time.
// This is the initial version I solved day 6 with.
// The classes and records are unnecessary and make this
// run slower (~17ms, ~25ms).

// Day 6: Obscured Airfield
// Approach:
//  - General
//  - Part 1: 
//  - Part 2:
// Complexity:

/// <summary>
/// Solution for Advent of Code 2026 day 6.
/// </summary>
public sealed class Solution : Solution<string[][], long, string>
{
    private sealed class Grid
    {
        public readonly Dictionary<int, Light> Lights = [];

        public void BuildGrid(string[][] input)
        {
            foreach (var item in input)
            {
                int key = int.Parse(item[0]);
                var node = CollectionsMarshal.GetValueRefOrAddDefault(Lights, key, out _) ??= new(key);

                foreach (var connection in Parser.SplitBy(item[1], ","))
                {
                    key = int.Parse(connection);
                    var cNode = CollectionsMarshal.GetValueRefOrAddDefault(Lights, key, out _) ??= new(key);

                    node.Connections.Add(cNode);
                    cNode.Connections.Add(node);
                }
            }
        }

        public void Print() => Printer.WriteToConsole(Lights.Values);
    }

    private sealed class Light(int Id)
    {
        public int Id = Id;
        public HashSet<Light> Connections = [];

        public override string ToString()
            => $"ID: {Id} - Connections: {string.Join(", ", Connections.Select(c => c.Id))}\n";
    }

    protected override long Part1(string[][] input)
    {
        Grid grid = new();
        grid.BuildGrid(input);
        
        int lenToMiddle = (int)Math.Sqrt(grid.Lights.Count);

        var corners = grid.Lights.Values.Where(c => c.Connections.Count == 2);

        Dictionary<Light, int> timesFromCorners = [];
        foreach (var corner in corners)
        {
            HashSet<Light> visited = [];
            Queue<(Light light, int dist)> queue = [];

            queue.Enqueue((corner, 0));
            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                if (!visited.Add(node.light))
                    continue;

                int newCount = node.dist + 1;
                if (newCount == lenToMiddle)
                    CollectionsMarshal.GetValueRefOrAddDefault(timesFromCorners, node.light, out _)++;
                else
                    foreach (var con in node.light.Connections)
                        queue.Enqueue((con, newCount));
            }
        }

        if (PrintDebug) grid.Print();

        return timesFromCorners.MaxBy(c => c.Value).Key.Id;
    }

    private sealed record class Coordinate(int X, int Y)
    {
        public override string ToString() => $"{X},{Y}";
    }

    private static Dictionary<Coordinate, int> FindSolution(List<(Light light, Coordinate coords)> knownOnes, Light target)
    {
        int[] distances = new int[knownOnes.Count];
        for (int i = 0; i < knownOnes.Count; ++i)
        {
            HashSet<Light> visited = [];
            Queue<(Light light, int dist)> queue = [];

            queue.Enqueue((knownOnes[i].light, 0));
            while (queue.Count > 0)
            {
                var node = queue.Dequeue();

                if (node.light.Id == target.Id)
                {
                    distances[i] = node.dist;
                    break;
                }
                if (!visited.Add(node.light))
                    continue;

                foreach (var con in node.light.Connections)
                    queue.Enqueue((con, node.dist + 1));
            }
        }

        Dictionary<Coordinate, int> coordinates = [];
        for (int j = 0; j < knownOnes.Count; j++)
        {
            var d = distances[j];
            var coords = knownOnes[j].coords;
            for (int k = -d; k <= d; ++k)
            {
                var dy = d - Math.Abs(k);

                CollectionsMarshal.GetValueRefOrAddDefault(
                    coordinates, new(coords.X + k, coords.Y + dy), out _)++;
                
                if (dy != 0) // Eliminates duplicates
                    CollectionsMarshal.GetValueRefOrAddDefault(
                        coordinates, new(coords.X + k, coords.Y - dy), out _)++;
            }
        }

        return coordinates;
    }

    private static Coordinate? OnlyOneRemaining(Dictionary<Coordinate, int> coordinates, int max)
    {
        Coordinate? coordinate = null;
        foreach (var (c, count) in coordinates)
        {
            if (count != max) continue;
            if (coordinate is not null) return null;
            coordinate = c;
        }
        return coordinate;
    }

    protected override string Part2(string[][] input)
    {
        Grid grid = new();
        grid.BuildGrid(input);

        // Three coordinates defined in the puzzle description
        List<(Light light, Coordinate coords)> knownOnes =
        [
            (grid.Lights[1], PrintDebug ? new(1, 0) : new(47, 30)),
            (grid.Lights[2], PrintDebug ? new(0, 2) : new(29, 59)),
            (grid.Lights[3], PrintDebug ? new(2, 0) : new(56, 35))
        ];

        Light target = grid.Lights[PrintDebug ? 7 : 2026];

        int i = 4; // Ids 1-3 known
        Coordinate? coordinate = null;
        // This finds enough unique indexes such that it can pinpoint the target correctly.
        // Trilateration doesn't work perfectly discrete Manhattan grids as the circles
        // are in reality diamonds and have overlap.
        while (i <= grid.Lights.Count)
        {
            var coordinates = FindSolution(knownOnes, target);

            coordinate = OnlyOneRemaining(coordinates, knownOnes.Count);
            if (coordinate is not null)
                break;

            while (i <= grid.Lights.Count)
            {
                if (!grid.Lights.TryGetValue(i++, out var light))
                    continue;

                coordinates = FindSolution(knownOnes, light);

                if (OnlyOneRemaining(coordinates, knownOnes.Count) is { } c)
                {
                    knownOnes.Add((light, c));
                    break;
                }
            }
        }

        return coordinate?.ToString() ?? "";
    }

    protected override string[][] Parse(string inputFile)
    {
        return [.. InputReader.ReadInputLines(inputFile).Select(l => Parser.SplitBy(l, "-"))];
    }
}
