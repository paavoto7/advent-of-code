using Utils;

namespace AoC2026.Day09;

// Day 9: Peaceful Parlor
// Approach:
//  - General
//  - Part 1: 
//  - Part 2:
// Complexity:

/// <summary>
/// Solution for Advent of Code 2026 day 9.
/// </summary>
public sealed class Solution : Solution<string[], long>
{
    private readonly record struct Point(char Trace, int Row, int Col)
    {
        public static (int row, int col) Difference(Point first, Point second) => (first.Row - second.Row, first.Col - second.Col);
        public override readonly string ToString() => Trace.ToString();
        public readonly Point WithNewTrace(char newTrace) => new(newTrace, Row, Col);
    }

    private static readonly (int Row, int Col)[] _directions =
    [
        (-1, 0), (0, 1), (1, 0), (0, -1),
    ];
    private const int Left = 3; private const int Right = 1;
    private const int Up = 0; private const int Down = 2;

    private enum TileType { OOB, Not, NotAccessible, RD, LD, RU, LU, UD, LR }

    private static TileType CanConnect(Point cPoint, Point curPoint)
    {
        var (row, col) = Point.Difference(cPoint, curPoint);

        return cPoint.Trace switch
        {
            'F' => row == -1 || col == -1 ? TileType.RD : TileType.NotAccessible,
            '7' => row == -1 || col == 1 ? TileType.LD : TileType.NotAccessible,
            'L' => row == 1 || col == -1 ? TileType.RU : TileType.NotAccessible,
            'J' => row == 1 || col == 1 ? TileType.LU : TileType.NotAccessible,
            '|' => (row == 1 || row == -1) && col == 0 ? TileType.UD : TileType.NotAccessible,
            '-' => (col == 1 || col == -1) && row == 0 ? TileType.LR : TileType.NotAccessible,
            'W' or '#' => TileType.OOB,
            '.' => TileType.Not,
            _ => throw new Exception(),
        };
    }

    private static bool Insert(Point[][] grid, Point point, TileType[] tileTypes, bool isPart2 = false)
    {
        var notCount = tileTypes.Count(TileType.Not);
        if (notCount >= 3) return false;

        static bool isNotOobOrNotAccessible(TileType tileType) => tileType is not (TileType.NotAccessible or TileType.OOB);
        static bool isTraceTile(TileType tileType) => isNotOobOrNotAccessible(tileType) && tileType is not TileType.Not;

        if (IsTest)
            Printer.WriteToConsole(tileTypes);

        void setChar(char c) => grid[point.Row][point.Col] = point.WithNewTrace(c);
        
        int oobNotAccessCount = tileTypes.Count(TileType.OOB) + tileTypes.Count(TileType.NotAccessible);

        if (isPart2 && notCount + oobNotAccessCount == 3)
        {
            int n = Array.FindIndex(tileTypes, isTraceTile);
            if (n != -1)
            {
                var dir = _directions[n];
                var possible = ExhaustLoop(grid, point, grid[point.Row + dir.Row][point.Col + dir.Col]);

                if (possible != -1)
                {
                    tileTypes[possible] = TileType.OOB;
                    oobNotAccessCount++;
                    notCount--;
                }
            }
        }

        if (notCount + oobNotAccessCount == 2)
        {
            bool leftOpen = isNotOobOrNotAccessible(tileTypes[Left]) && (tileTypes[Left] == TileType.LR || tileTypes[Left] == TileType.RD || tileTypes[Left] == TileType.RU);
            bool rightOpen = isNotOobOrNotAccessible(tileTypes[Right]) && (tileTypes[Right] == TileType.LR || tileTypes[Right] == TileType.LD || tileTypes[Right] == TileType.LU);
            bool upOpen = isNotOobOrNotAccessible(tileTypes[Up]) && (tileTypes[Up] == TileType.UD || tileTypes[Up] == TileType.LD || tileTypes[Up] == TileType.RD);
            bool downOpen = isNotOobOrNotAccessible(tileTypes[Down]) && (tileTypes[Down] == TileType.UD || tileTypes[Down] == TileType.RU || tileTypes[Down] == TileType.LU);

            if (leftOpen && rightOpen)
                setChar('-');
            else if (leftOpen)
            {
                setChar(downOpen ? '7' : 'J');
            }
            else if (rightOpen)
            {
                setChar(downOpen ? 'F' : 'L');
            }
            else if (upOpen && downOpen)
            {
                setChar('|');
            }
        }
        else if (oobNotAccessCount > 1 && oobNotAccessCount < 4)
        {
            bool LeftClosed = !isNotOobOrNotAccessible(tileTypes[Left]);
            bool RightClosed = !isNotOobOrNotAccessible(tileTypes[Right]);
            bool UpClosed = !isNotOobOrNotAccessible(tileTypes[Up]);
            bool DownClosed = !isNotOobOrNotAccessible(tileTypes[Down]);

            if (LeftClosed && RightClosed)
            {
                setChar('|');
            }
            else if (LeftClosed)
            {
                setChar(UpClosed ? 'F' : 'L');
            }
            else if (RightClosed)
            {
                setChar(UpClosed ? '7' : 'J');
            }
            else if (DownClosed && UpClosed)
            {
                setChar('-');
            }
            else if (oobNotAccessCount == 3)
            {
                setChar(LeftClosed || RightClosed ? '-' : '|');
            }
        }
        else
            return false;

        return true;
    }

    private static long TileToMs(Point point) => point.Trace switch
    {
        '#' or '.' => 0,
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0,
    };

    private static long CountTraces(Point[][] grid)
    {
        long result = 0;

        // Padding makes this a bit weird to read
        for (long i = 1; i < grid.Length - 1; ++i)
        {
            long it = i - 1;
            for (long j = 1; j < grid[i].Length - 1; ++j)
            {
                result += TileToMs(grid[i][j]) * (1 + it + (j - 1) * 1000);
            }
        }

        return result;
    }

    private static Point[][] BuildGrid(string[] input)
    {
        // Padding
        int height = input.Length + 2;
        int width = input[0].Length + 2;

        Point[][] grid = new Point[height][];
        for (int i = 0; i < height; ++i)
        {
            grid[i] = new Point[width];
            for (int j = 0; j < width; ++j)
            {
                bool isBorder = i == 0 || j == 0 || i == height - 1 || j == width - 1;
                grid[i][j] = new(isBorder ? 'W' : input[i-1][j-1], i, j);
            }
        }

        return grid;
    }

    protected override long Part1(string[] input)
    {
        var grid = BuildGrid(input);

        if (IsTest)
            Printer.WriteToConsole(grid);

        TileType[] possible = new TileType[_directions.Length];
        
        while (true)
        {
            int anyChanged = 0;
            for (int i = 1; i < grid.Length - 1; ++i)
            {
                var curRow = grid[i];
                for (int j = 1; j < curRow.Length - 1; ++j)
                {
                    var curTile = curRow[j];
                    if (curTile.Trace != '.')
                        continue;
                    for (int k = 0; k < _directions.Length; ++k)
                    {
                        var dir = _directions[k];
                        var cRow = curTile.Row + dir.Row;
                        var cCol = curTile.Col + dir.Col;
                        
                        possible[k] = CanConnect(grid[cRow][cCol], curTile);
                    }
                    anyChanged += Insert(grid, curTile, possible) ? 1 : 0;
                }
            }
            if (anyChanged == 0)
                break;
        }

        if (IsTest)
            Printer.WriteToConsole(grid);

        return CountTraces(grid);
    }

    /// <summary>
    /// Find if the loop ends in a dot that is one of points neighbours
    /// </summary>
    private static int ExhaustLoop(Point[][] grid, Point point, Point side)
    {
        Point prev = point;
        while (true)
        {
            for (int k = 0; k < _directions.Length; ++k)
            {
                var dir = _directions[k];
                var cRow = side.Row + dir.Row;
                var cCol = side.Col + dir.Col;

                var curr = grid[cRow][cCol];
                if (curr == prev) continue;

                if (CanConnect(side, curr) is not (TileType.NotAccessible or TileType.OOB))
                {
                    if (curr.Trace != '.')
                    {
                        prev = side;
                        side = curr;
                        break;
                    }

                    for (int n = 0; n < _directions.Length; ++n)
                    {
                        if (point.Row + _directions[n].Row == cRow && point.Col + _directions[n].Col == cCol)
                            return n;
                    }
                    return -1;
                }
            }

        }
    }

    protected override long Part2(string[] input)
    {
        var grid = BuildGrid(input);

        if (IsTest)
            Printer.WriteToConsole(grid);

        TileType[] possible = new TileType[_directions.Length];

        while (true)
        {
            // The goal is to form a closed loop i.e. no dots exist anymore
            bool hadDots = false;
            for (int i = 1; i < grid.Length - 1; ++i)
            {
                for (int j = 1; j < grid[i].Length - 1; ++j)
                {
                    var curTile = grid[i][j];
                    if (curTile.Trace != '.')
                        continue;
                    hadDots = true;
                    for (int k = 0; k < _directions.Length; ++k)
                    {
                        var cRow = curTile.Row + _directions[k].Row;
                        var cCol = curTile.Col + _directions[k].Col;

                        possible[k] = CanConnect(grid[cRow][cCol], curTile);
                    }
                    Insert(grid, curTile, possible, isPart2: true);
                }
            }
            if (!hadDots)
                break;
        }

        if (IsTest)
            Printer.WriteToConsole(grid);

        return CountTraces(grid);
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
