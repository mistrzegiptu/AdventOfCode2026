using System.Text;

internal class Program
{
    private static readonly string _pattern = "roygbv";
    private static readonly string _reversePattern = "rvbgyo";
    private static Dictionary<char, int> _mapping = _pattern.ToDictionary(x => x, _pattern.IndexOf);

    public static void Main(string[] args)
    {
        var input = File.ReadAllText("../../../test_input.txt");

        var steps = CalculateSteps(input);

        var groups = input.ToLookup(c => c);
        var reordered = _reversePattern.SelectMany(c => groups[c]);

        Console.WriteLine(steps);
        Console.WriteLine(CalculateSteps(reordered));
    }

    public static int CalculateSteps(IEnumerable<char> input)
    {
        var steps = 0;
        var currentPosition = 0;
        var size = _pattern.Length;
        foreach (var c in input)
        {
            var dist = (_mapping[c] - currentPosition + size) % size;
            steps += dist > 0 ? dist : size;
            currentPosition = _mapping[c];
        }

        return steps;
    }
}
