using System.Text;

var input = File.ReadAllLines("../../../input.txt").Select(x=>x.Split(": ")).ToArray();

var seed = input[0].Last();
var start = long.Parse(input[1].Last()) + 100000000000000;
var length = int.Parse(input[2].Last());

var delta = 1 + 4 * start * 2;
var end = (long)((1 + Math.Sqrt(delta)) / 2);

var sb = new StringBuilder(seed);

var i = 1;
while (sb.Length <= 2 * end)
{
    var toAdd = new char[i];
    sb.CopyTo(i - 1, toAdd, i);
    Array.Reverse(toAdd);
    sb.Append(toAdd);
    i++;
}

var leftX = start - seed.Length - (end * (end - 1) / 2) - 1;
var rightX = leftX + length;

var result = new StringBuilder();
if(leftX < 0)
{
    for (long j = end - 2; j < end - 2 - leftX; j++)
        result.Append(sb[(int)j]);

    for (long j = 0; j < rightX; j++)
        result.Append(sb[(int)(2 * end - j - 2)]);
}
else
{
    for (long j = leftX; j < rightX; j++)
        result.Append(sb[(int)(2 * end - j - 2)]);
}

Console.WriteLine(result.ToString());