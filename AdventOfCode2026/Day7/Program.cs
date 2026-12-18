using System.Xml.Linq;

internal class Program
{
    private static void Main(string[] args)
    {
        var input = File.ReadLines("../../../test_input.txt");
        var dictionary = new Dictionary<string, List<INode>>();

        foreach(var line in input)
        {
            var split = line.Split(" ");
            var label = split.First();

            if (line.Contains("at"))
            {
                var point = split.Last().Split(",").Select(int.Parse).ToList();

                var node = new AtNode { X = point[0], Y = point[1] };
                if (!dictionary.TryAdd(label, [node]))
                {
                    dictionary[label].Add(node);
                }
            }
            else if(line.Contains("from"))
            {
                var point = split.Skip(2).First().Split(",").Select(int.Parse).ToList();
                var fromLabel = split.Last();

                var node = new FromNode { X = point[0], Y = point[1], Node = fromLabel };
                if (!dictionary.TryAdd(label, [node]))
                {
                    dictionary[label].Add(node);
                }
            }
            else if(line.Contains("between"))
            {
                var leftLabel = split.Last();
                var rightLabel = split.Skip(3).First();

                var node = new BetweenNode { Left = leftLabel, Right = rightLabel };
                if (!dictionary.TryAdd(label, [node]))
                {
                    dictionary[label].Add(node);
                }
            }
        }

        var shovelPosition = dictionary["SHOVEL"].Select(p => p.GetPosition(dictionary)).First().FirstOrDefault();
        var xPosition = dictionary["X"].Select(p => p.GetPosition(dictionary)).First().FirstOrDefault();

        Console.WriteLine(shovelPosition.x + ", " + shovelPosition.y);
        Console.WriteLine(xPosition.x + ", " + xPosition.y);
    }
}

interface INode
{
    IEnumerable<(int x, int y)> GetPosition(Dictionary<string, List<INode>> nodes);
}

class AtNode: INode
{
    public int X, Y;
    public IEnumerable<(int x, int y)> GetPosition(Dictionary<string, List<INode>> nodes)
    {
        yield return (X, Y);
    }
}

class FromNode : INode
{
    public int X, Y;
    public string Node;

    public IEnumerable<(int x, int y)> GetPosition(Dictionary<string, List<INode>> nodes)
    {
        if (nodes.ContainsKey(Node))
        {
            foreach (var node in nodes[Node])
            {
                foreach (var position in node.GetPosition(nodes))
                    yield return (position.x + X, position.y + Y);
            }
        }
        else
        {
            //Look into keys and calc value
        }
    }
}

class BetweenNode : INode
{
    public string Right;
    public string Left;

    public IEnumerable<(int x, int y)> GetPosition(Dictionary<string, List<INode>> nodes)
    {
        foreach (var leftNode in nodes[Left])
        {
            foreach (var leftPosition in leftNode.GetPosition(nodes))
            {
                foreach (var rightNode in nodes[Right])
                {
                    foreach(var rightPosition in rightNode.GetPosition(nodes))
                        yield return ((leftPosition.x + rightPosition.x) / 2, (leftPosition.y + rightPosition.y) / 2);
                }
            }
        }
    }
}