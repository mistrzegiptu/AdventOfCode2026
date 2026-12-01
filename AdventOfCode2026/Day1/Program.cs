var result = File.ReadLines("../../../input.txt")
    .CountBy(int.Parse)
    .OrderBy(x => x.Value)
    .Take(3)
    .Select(x => x.Key)
    .Aggregate(1, (acc, n) => acc * n);

Console.WriteLine(result);