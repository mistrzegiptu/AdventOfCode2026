using System.Diagnostics;

class Program
{
    private static (int x, int y) _firstCoords = (47, 30);
    private static (int x, int y) _secondCoords = (29, 59);
    private static (int x, int y) _thirdCoords = (56, 35);

    //private static (int x, int y) _firstCoords = (11, 20);
    //private static (int x, int y) _secondCoords = (10, 22);
    //private static (int x, int y) _thirdCoords = (12, 20);

    static void Main()
    {
        var input = File.ReadLines("../../../input.txt");

        var connections = new Dictionary<int, List<int>>();

        foreach (var line in input)
        {
            var split = line.Split("-");

            var leftId = split.First();
            var rightIds = split.Last().Split(",");

            foreach (var id in rightIds)
            {
                AddConnection(connections, int.Parse(leftId), int.Parse(id));
                AddConnection(connections, int.Parse(id), int.Parse(leftId));
            }
        }

        var n = Convert.ToInt32(Math.Sqrt(connections.Count));
        var map = new int[n, n];

        var corners = connections.Where(x => x.Value.Count == 2);
        var outer = connections.Where(x => x.Value.Count == 3);

        var processed = new HashSet<int>();

        var corner = corners.First();
        map[0, 0] = corner.Key;
        processed.Add(corner.Key);

        for (int c = 1; c < n; c++)
        {
            var prev = map[0, c - 1];
            var next = connections[prev].First(id => !processed.Contains(id) && connections[id].Count <= 3);
            
            map[0, c] = next;
            processed.Add(next);
        }

        for (int r = 1; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                var above = map[r - 1, c];
                var next = connections[above].First(id => !processed.Contains(id));

                map[r, c] = next;
                processed.Add(next);
            }
        }

        var rotated = (int[,])map.Clone();
        var match = new int[n, n];
        for (int i = 0; i < 4; i++)
        {
            rotated = Rotate90Degrees(rotated);
            if (!ValidatePosition(rotated))
            {
                var reflected = DiagonalReflection(rotated);
                if (!ValidatePosition(reflected))
                {
                    var antiReflected = DiagonalReflection(reflected, true);
                    if (ValidatePosition(reflected))
                    {
                        match = antiReflected;
                        break;
                    }
                }
                else
                {
                    match = reflected;
                    break;
                }
            }
            else
            {
                match = rotated;
                break;
            }
        }

        var firstCoords = FindIndices(match, 1);
        var targetCoords = FindIndices(match, 2026);

        var deltaX = targetCoords.i - firstCoords.i;
        var deltaY = targetCoords.j - firstCoords.j;

        Console.WriteLine(map[n / 2, n / 2]);
        Console.WriteLine($"{_firstCoords.x + deltaX}, {_firstCoords.y + deltaY}");
    }

    private static bool ValidatePosition(int[,] map)
    {
        (int x, int y) oneCoords = FindIndices(map, 1);
        (int x, int y) twoCoords = FindIndices(map, 2);
        (int x, int y) threeCoords = FindIndices(map, 3);

        return oneCoords.x - twoCoords.x == _firstCoords.x - _secondCoords.x &&
               oneCoords.y - twoCoords.y == _firstCoords.y - _secondCoords.y &&
               oneCoords.x - threeCoords.x == _firstCoords.x - _thirdCoords.x &&
               oneCoords.y - threeCoords.y == _firstCoords.y - _thirdCoords.y &&
               twoCoords.x - threeCoords.x == _secondCoords.x - _thirdCoords.x &&
               twoCoords.y - threeCoords.y == _secondCoords.y - _thirdCoords.y;
    }

    private static int[,] DiagonalReflection(int[,] input, bool antiDiagonal = false)
    {
        int n = input.GetLength(0);
        var result = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if(!antiDiagonal)
                    result[j, i] = input[i, j];
                else
                    result[n - 1 - j, n - 1 - i] = input[i, j];
            }
        }

        return result;
    }

    private static int[,] Rotate90Degrees(int[,] input)
    {
        int n = input.GetLength(0);
        var result = new int[n, n];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                result[j, n - 1 - i] = input[i, j];

        return result;
    }

    private static (int i, int j) FindIndices(int[,] map, int id)
    {
        for (int i = 0; i < map.GetLength(0); i++)
        {
            for (int j = 0; j < map.GetLength(1); j++)
            {
                if (map[i, j] == id)
                    return (i, j);
            }
        }

        return (-1, -1);
    }

    private static void AddConnection(Dictionary<int, List<int>> connections, int key, int value)
    {
        if (!connections.TryAdd(key, [value]))
        {
            connections[key].Add(value);
        }
    }
}