using System.Runtime.InteropServices;
using Utils;

namespace AoC2026.Day07;

// Day 7: Lava Flows
// Approach:
//  - General
//  - Part 1: 
//  - Part 2:
// Complexity:

/// <summary>
/// Solution for Advent of Code 2026 day 7.
/// </summary>
public sealed class Solution : Solution<string[], string>
{
    private const string Shovel = "SHOVEL";
    private const string X = "X";

    private class Location(string ID)
    {
        public readonly bool IsShovel = ID == Shovel;
        public readonly string ID = ID;
        public bool IsCalculated = false;
        public int? X = null;
        public int? Y = null;
        public (int x, int y)? From = null;
        public Location? First = null;
        public Location? Second = null;
        public bool IsBetween => First is not null && Second is not null;
        public override string ToString()
        {
            return $"Location {ID} at ({X},{Y}) from {From} between {First?.ID} and {Second?.ID}";
        }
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
        if (location.IsBetween)
        {
#pragma warning disable CS8604 // Possible null reference argument.
            ExploreTree(location.First);
            location.First.IsCalculated = true;
            ExploreTree(location.Second);
#pragma warning restore CS8604 // Possible null reference argument.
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

        var shovel = locations[Shovel];

        ExploreTree(shovel);

        if (IsTest)
            foreach (var x in locations)
                Console.WriteLine(x.Value);
        
        return $"{shovel.X},{shovel.Y}";
    }

    protected override string Part2(string[] input)
    {
        var locations = BuildGraph(input);

        var x = locations[X];

        var n = locations.Where(l => l.Value?.First?.ID == X || l.Value?.First?.ID == X).ToList();

        Console.WriteLine(locations["BH"]);
        Console.WriteLine(n.Count);

        Printer.WriteToConsole(n);

        ExploreTree(x);

        return $"{x.X},{x.Y}";
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
