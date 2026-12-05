using System.Text;

internal class Program
{
    public static void Main(string[] args)
    {
        var input = File.ReadLines("../../../input.txt");
        var result = 0;
        var longBarcode = new StringBuilder();

        foreach (var line in input)
        {
            longBarcode.Append(line);

            var keys = line.GroupBy(x => x).Select(x => x.Key);
            var instructions = line.Where(x => x != '?').Distinct().ToArray();

            if (keys.All(x => x == '?') || keys.Count(x => x != '?') == 1)
            {
                result += 1;
                continue;
            }

            var patterns = GeneratePattern(line.Length, instructions);

            result += patterns.First(x => MatchPattern(line, x)).Length;
        }

        var longResult = 0;
        for (int i = 1; i < longBarcode.Length; i++)
        {
            bool isCorrect = true;

            for (int j = 0; j < i; j++)
            {
                if (longBarcode[j] == '?' || longBarcode[j + i] == '?')
                    continue;
                if (longBarcode[j] != longBarcode[j + i])
                {
                    isCorrect = false;
                    break;
                }
            }

            if (isCorrect && MatchPattern(longBarcode.ToString(), longBarcode.ToString()[..i]))
            {
                longResult = i;
                break;
            }
        }

        Console.WriteLine(result);
        Console.WriteLine(longResult);
    }

    private static bool MatchPattern(string pattern, string barcode)
    {
        if (string.IsNullOrEmpty(barcode))
            return false;

        var n = barcode.Length;
        for (int i = 0; i < pattern.Length; i++)
        {
            if (pattern[i] == '?' || barcode[i % n] == '?')
                continue;
            if (barcode[i % n] != pattern[i])
                return false;
        }

        return true;
    }

    private static IEnumerable<string> GeneratePattern(string current, int maxLen, char[] instructions)
    {
        if(current.Length > maxLen)
            yield break;

        foreach (var instruction in instructions)
        {
            var next = current + instruction;

            yield return current;

            foreach (var pattern in GeneratePattern(next, maxLen, instructions))
            {
                yield return pattern;
            }
        }
    }

    private static IEnumerable<string> GeneratePattern(int maxLen, char[] instructions)
    {
        var queue = new Queue<string>([string.Empty]);

        for (int i = 0; i < maxLen; i++)
        {
            for (int j = 0; j < (int)Math.Pow(instructions.Length, i + 1); j++)
            {
                var current = queue.Dequeue();
                foreach (var instruction in instructions)
                {
                    var next = current + instruction;

                    queue.Enqueue(next);

                    yield return next;
                }
            }
        }
    }
}