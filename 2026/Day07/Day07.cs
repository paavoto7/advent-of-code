using System.Runtime.InteropServices;
using Utils;

namespace AoC2026.Day07;

// Day 7: Lava Flows
// Approach:
//  - A path of the locations is built based on the rules.
//  - This allows to calculate the tree from the wanted node
//  - down and then just stop when there is no more to do.
//  - Part 1: What is above, this works very well running in 2-3ms
//  - Part 2: Is impossible with what I have for part 1
// Complexity: O(n), where n is the amount of nodes.
// The tree plays a part so shovels subgraph is also in it.

/// <summary>
/// Solution for Advent of Code 2026 day 7.
/// </summary>
public sealed class Solution : Solution<string[], string>
{
    private class Location(string ID)
    {
        public readonly string ID = ID;
        public bool IsCalculated = false;
        public int? X = null;
        public int? Y = null;
        public (int x, int y)? From = null;
        public Location? First = null;
        public Location? Second = null;
        public override string ToString() => $"Location {ID} at ({X},{Y}) from {From} between {First?.ID} and {Second?.ID}";
    }

    private static void ExploreTree(Location location)
    {
        if (location.IsCalculated)
            return;
        if (location.First is null && location.Second is null)
            return;

        if (location.From is { } from && location.First is not null)
        {
            ExploreTree(location.First);
            location.First.IsCalculated = true;

            location.X = location.First.X + from.x;
            location.Y = location.First.Y + from.y;
            location.IsCalculated = true;
        }
        if (location.First is not null && location.Second is not null)
        {
            ExploreTree(location.First);
            location.First.IsCalculated = true;

            ExploreTree(location.Second);
            location.Second.IsCalculated = true;

            location.X = (location.First.X + location.Second.X) / 2;
            location.Y = (location.First.Y + location.Second.Y) / 2;
            location.IsCalculated = true;
        }
    }

    private static Dictionary<string, Location> BuildGraph(string[] input)
    {
        Dictionary<string, Location> locations = [with(input.Length)];
        foreach (var instruction in input)
        {
            string[] parts = instruction.Split(' ');
            string id = parts[0];

            var loc = CollectionsMarshal.GetValueRefOrAddDefault(locations, id, out _) ??= new(id);
            if (parts.AsSpan(2).Contains("between"))
            {
                var firstId = parts[^3];
                loc.First = (CollectionsMarshal.GetValueRefOrAddDefault(locations, firstId, out _) ??= new(firstId));

                var secondId = parts[^1];
                loc.Second = (CollectionsMarshal.GetValueRefOrAddDefault(locations, secondId, out _) ??= new(secondId));
            }
            else if (parts.AsSpan(2).Contains("from"))
            {
                string[] fromParts = parts[2].Split(',');
                loc.From = (int.Parse(fromParts[0]), int.Parse(fromParts[1]));
                loc.First = (CollectionsMarshal.GetValueRefOrAddDefault(locations, parts[^1], out _) ??= new(parts[^1]));
            }
            else
            {
                string[] coords = parts[^1].Split(',');
                loc.X = int.Parse(coords[0]);
                loc.Y = int.Parse(coords[1]);
            }
        }
        return locations;
    }

    protected override string Part1(string[] input)
    {
        var locations = BuildGraph(input);
        var shovel = locations["SHOVEL"];

        ExploreTree(shovel);

        if (PrintDebug)
            foreach (var x in locations)
                Console.WriteLine(x.Value);
        
        return $"{shovel.X},{shovel.Y}";
    }

    protected override string Part2(string[] input)
    {
        return $"Not happening with this approach.";
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
