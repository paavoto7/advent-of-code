using Utils;

namespace AoC2026.Day09;

// Day 9: Peaceful Parlor
// Approach:
//  - Insert a correct trace for a point if allowed by the rules.
//    Insert has three rules, one of which is for part 2 only.
//    The special rule just makes sure no internal loops appear
//    that would break the bigger connected one.
//  - Part 1: Scan the grid until nothing was inserted.
//  - Part 2: Pretty much same, but using a queue insted of naively scanning.
//    Could use same for part 1, but I'll leave it just to remember.
// Complexity: Quite hard to determine exactly, but something along the lines of:
// Upper bound O(N^3), realistic worst case around O(N^2), typical close to linear O(N).
// (where N is number of cells)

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

    private enum TileType { Wall, Empty, NotAccessible, Accessible }

    private static TileType CanConnect(Point cPoint, Point curPoint)
    {
        var (row, col) = Point.Difference(cPoint, curPoint);

        return cPoint.Trace switch
        {
            'F' => row == -1 || col == -1 ? TileType.Accessible : TileType.NotAccessible,
            '7' => row == -1 || col == 1 ? TileType.Accessible : TileType.NotAccessible,
            'L' => row == 1 || col == -1 ? TileType.Accessible : TileType.NotAccessible,
            'J' => row == 1 || col == 1 ? TileType.Accessible : TileType.NotAccessible,
            '|' => (row == 1 || row == -1) && col == 0 ? TileType.Accessible : TileType.NotAccessible,
            '-' => (col == 1 || col == -1) && row == 0 ? TileType.Accessible : TileType.NotAccessible,
            'W' or '#' => TileType.Wall,
            '.' => TileType.Empty,
            _ => throw new Exception(),
        };
    }

    private static bool Insert(Point[][] grid, Point point, TileType[] tileTypes, bool isPart2 = false)
    {
        var notCount = tileTypes.Count(TileType.Empty);
        if (notCount >= 3) return false;

        static bool isClosed(TileType tileType) => tileType is (TileType.NotAccessible or TileType.Wall);
        static bool isTraceTile(TileType tileType) => !isClosed(tileType) && tileType is not TileType.Empty;

        if (PrintDebug)
            Printer.WriteToConsole(tileTypes);

        void setChar(char c) => grid[point.Row][point.Col] = point.WithNewTrace(c);
        
        int wallNotAccessCount = tileTypes.Count(TileType.Wall) + tileTypes.Count(TileType.NotAccessible);

        if (isPart2 && notCount == 2 && wallNotAccessCount == 1)
        {
            int n = Array.FindIndex(tileTypes, isTraceTile);
            if (n != -1)
            {
                int possible = DoesLoopEndAtNeighbour(grid, point,
                    grid[point.Row + _directions[n].Row][point.Col + _directions[n].Col]);

                if (possible != -1)
                {
                    tileTypes[possible] = TileType.Wall;
                    wallNotAccessCount++;
                    notCount--;
                }
            }
        }

        // These could be simplified/shortened but I'll leave them as is
        if (notCount + wallNotAccessCount == 2)
        {
            bool leftOpen = isTraceTile(tileTypes[Left]);
            bool rightOpen = isTraceTile(tileTypes[Right]);
            bool upOpen = isTraceTile(tileTypes[Up]);
            bool downOpen = isTraceTile(tileTypes[Down]);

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
        else if (wallNotAccessCount > 1 && wallNotAccessCount < 4)
        {
            bool LeftClosed = isClosed(tileTypes[Left]);
            bool RightClosed = isClosed(tileTypes[Right]);
            bool UpClosed = isClosed(tileTypes[Up]);
            bool DownClosed = isClosed(tileTypes[Down]);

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
            else if (wallNotAccessCount == 3)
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
                // W for wall
                grid[i][j] = new(isBorder ? 'W' : input[i-1][j-1], i, j);
            }
        }

        return grid;
    }

    protected override long Part1(string[] input)
    {
        var grid = BuildGrid(input);

        if (PrintDebug)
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
                        var cRow = curTile.Row + _directions[k].Row;
                        var cCol = curTile.Col + _directions[k].Col;
                        
                        possible[k] = CanConnect(grid[cRow][cCol], curTile);
                    }
                    anyChanged += Insert(grid, curTile, possible) ? 1 : 0;
                }
            }
            if (anyChanged == 0)
                break;
        }

        if (PrintDebug)
            Printer.WriteToConsole(grid);

        return CountTraces(grid);
    }

    /// <summary>
    /// Find if the loop ends in a dot that is one of points neighbours
    /// </summary>
    private static int DoesLoopEndAtNeighbour(Point[][] grid, Point point, Point side)
    {
        Point prev = point;
        while (true)
        {
            for (int k = 0; k < _directions.Length; ++k)
            {
                var cRow = side.Row + _directions[k].Row;
                var cCol = side.Col + _directions[k].Col;

                var curr = grid[cRow][cCol];
                if (curr == prev) continue;

                if (CanConnect(side, curr) is not (TileType.NotAccessible or TileType.Wall))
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

        if (PrintDebug)
            Printer.WriteToConsole(grid);

        Queue<Point> queue = [];
        void EnqueueAllDots()
        {
            foreach (var row in grid)
                foreach (var tile in row)
                    if (tile.Trace == '.')
                        queue.Enqueue(tile);
        }

        EnqueueAllDots();

        TileType[] possible = new TileType[_directions.Length];
        while (queue.Count > 0)
        {
            var curTile = queue.Dequeue();
            if (queue.Count == 0)
            {
                EnqueueAllDots();
            }
            // Point is a struct record so changes don't sync there
            if (grid[curTile.Row][curTile.Col].Trace != '.')
                continue;

            for (int k = 0; k < _directions.Length; ++k)
            {
                var cRow = curTile.Row + _directions[k].Row;
                var cCol = curTile.Col + _directions[k].Col;

                possible[k] = CanConnect(grid[cRow][cCol], curTile);
            }

            if (!Insert(grid, curTile, possible, isPart2: true))
                continue;

            // If insertion happened, enqueue the neighbours that remain empty
            for (int k = 0; k < _directions.Length; ++k)
            {
                var cRow = curTile.Row + _directions[k].Row;
                var cCol = curTile.Col + _directions[k].Col;

                if (grid[cRow][cCol].Trace == '.')
                    queue.Enqueue(grid[cRow][cCol]);
            }
        }

        if (PrintDebug)
            Printer.WriteToConsole(grid);

        return CountTraces(grid);
    }

    protected override string[] Parse(string inputFile)
    {
        return InputReader.ReadInputLines(inputFile);
    }
}
