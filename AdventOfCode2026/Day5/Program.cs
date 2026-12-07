internal class Program
{
    public static void Main(string[] args)
    {
        var input = File.ReadAllText("../../../input.txt");

        var buttons = input.Split(" ").Select(s => s.Replace("[", "").Replace("]", "")).ToList();

        var result = GenerateValues(buttons, 0, 3);
        var resultForAll = GenerateAllValues(buttons);

        Console.WriteLine(result.Distinct().Sum());
        Console.WriteLine(resultForAll.Distinct().Sum());
    }

    public static IEnumerable<int> GenerateValues(List<string> buttons, int value = 0, int depth = 3)
    {
        if (depth == 0)
        {
            yield return value;
            yield break;
        }

        foreach (var button in buttons)
        {
            var values = GenerateValues(buttons, ApplyButton(button, value), depth - 1);

            foreach (var val in values)
                yield return val;
        }
    }

    public static IEnumerable<int> GenerateAllValues(List<string> buttons)
    {
        var stack = new Stack<int>([0]);
        HashSet<(int, string)> alreadyPressed = [];

        while (stack.TryPop(out var value))
        {
            yield return value;

            foreach (var button in buttons)
            {
                var newValue = ApplyButton(button, value);
                if(newValue < 10000 && alreadyPressed.Add((value, button)))
                    stack.Push(newValue);
            }
        }
    }

    public static int ApplyButton(string button, int value)
    {
        return button switch
        {
            ['*', var multiplier] => value * (multiplier - '0'),
            ['/', var factor] => value / (factor - '0'),
            [var left, '-', '>', var right] => int.Parse(value.ToString().Replace(left, right)),
            "oct" => int.Parse(Convert.ToString(value, 8)),
            "bksp" => value / 10,
            _ => value * 10 + int.Parse(button)
        };
    }
}