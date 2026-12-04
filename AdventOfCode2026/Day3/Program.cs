internal class Program
{
    private static char[,] _map;
    private static readonly HashSet<(int, int)> _corners = [];

    public static void Main(string[] args)
    {
        var input = File.ReadAllLines("../../../input.txt");

        _map = new char[input.Length, input[0].Length];

        for (int i = 0; i < input.Length; i++)
        {
            for (int j = 0; j < input[0].Length; j++)
            {
                _map[i, j] = input[i][j];

                if (input[i][j] == '#')
                    _corners.Add((i, j));
            }
        }

        var normalSquares = _corners.Sum(pair => CalculateSquares(pair.Item1, pair.Item2));
        var diagonalSquares = _corners.Sum(pair => CalculateDiagonalSquares(pair.Item1, pair.Item2));

        Console.WriteLine(normalSquares);
        Console.WriteLine(normalSquares + diagonalSquares);
    }

    private static int CalculateSquares(int y, int x)
    {
        var n = _map.GetLength(0);
        var m = _map.GetLength(1);

        var maxSearch = Math.Min(n - y, m - x);

        var squares = 0;
        for (int i = 1; i < maxSearch; i++)
        {
            if (_corners.Contains((y + i, x + i)) &&
                _corners.Contains((y, x + i)) &&
                _corners.Contains((y + i, x)))
            {
                squares++;
            }
        }

        return squares;
    }

    private static int CalculateDiagonalSquares(int y, int x)
    {
        var n = _map.GetLength(0);
        var m = _map.GetLength(1);

        var maxSearch = Math.Max(n - y, m - x);

        var squares = 0;
        for (int i = 1; i < maxSearch; i++)
        {
            for (int j = 1; j < maxSearch; j++)
            {
                if (_corners.Contains((y + i, x + j)) &&
                    _corners.Contains((y + i - j, x + i + j)) &&
                    _corners.Contains((y - j, x + i)))
                {
                    squares++;
                }
            }
        }

        return squares;
    }
}