using System.Diagnostics;

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void Run(string[] input) {
    var rules = new Dictionary<string, Rule>();

    foreach (var line in input) {
        var parts = line.Split(' ');
        if (!IsName(parts[0]))
            throw new FormatException($"Invalid rule: {line}");

        rules[parts[0]] = parts switch {
            [_, "is", "at", var position] =>
                new Rule { Kind = RuleKind.At, Position = Vec2.FromString(position) },
            [_, "is", var offset, "from", var reference] when IsName(reference) =>
                new Rule { Kind = RuleKind.From, Position = Vec2.FromString(offset), Reference = reference },
            [_, "is", "between", var first, "and", var second] when IsName(first) && IsName(second) =>
                new Rule { Kind = RuleKind.Between, First = first, Second = second },
            _ => throw new FormatException($"Invalid rule: {line}")
        };
    }

    // Recursively solve
    var point = Solve(rules, "SHOVEL");
    var result = point.ToString();

    Console.WriteLine($"Result: {result}");
}

static bool IsName(string name) {
    return name.Length > 0 && name.All(c => c is >= 'A' and <= 'Z');
}

Vec2 Solve(Dictionary<string, Rule> rules, string name) {
    var rule = rules[name];
    
    switch (rule.Kind) {
        case RuleKind.At:
            return rule.Position!;
        case RuleKind.From:
            var referencePoint = Solve(rules, rule.Reference!);
            return referencePoint + rule.Position!;
        case RuleKind.Between:
            var firstPoint = Solve(rules, rule.First!);
            var secondPoint = Solve(rules, rule.Second!);
            return Vec2.Midpoint(firstPoint, secondPoint);
        default:
            throw new Exception("Invalid rule kind");
    }
}
// MATH helpers

static int gcf(int a, int b) {
    while (b != 0) {
        var temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

static int lcm(int a, int b) => (a / gcf(a, b)) * b;

// For curve fitting, see the MathNet.Numerics package


// PERMUTATIONS

static IEnumerable<IEnumerable<T>> GetPermutations<T>(IEnumerable<T> items, int count) {
    var i = 0;
    foreach(var item in items) {
        if(count == 1) {
            yield return new T[] { item };
        }
        else {
            foreach(var result in GetPermutations(items.Skip(i + 1), count - 1)) {
                yield return new T[] { item }.Concat(result);
            }
        }
        i++;
    }
}

enum RuleKind { At, From, Between };

class Rule {
    public RuleKind Kind { get; set; }
    public Vec2? Position { get; set; }
    public string? Reference { get; set; }
    public string? First { get; set; }
    public string? Second { get; set; }
}

public record Vec2 (int X, int Y) {

    public override string ToString() => $"{X},{Y}";
    public static readonly Vec2 Zero = new(0, 0);
    public static readonly Vec2 North = new(0, -1);
    public static readonly Vec2 South = new(0, 1);
    public static readonly Vec2 West = new(-1, 0);
    public static readonly Vec2 East = new(1, 0);
    public static readonly Vec2 NorthWest = new(-1, -1);
    public static readonly Vec2 NorthEast = new(1, -1);
    public static readonly Vec2 SouthWest = new(-1, 1);
    public static readonly Vec2 SouthEast = new(1, 1);

    public static Vec2 FromString(string s) {
        var parts = s.Split(',');
        return new(int.Parse(parts[0]), int.Parse(parts[1]));
    }

    public static Vec2 Midpoint(Vec2 a, Vec2 b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);

    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);

    public static Vec2 operator *(Vec2 a, int b) => new(a.X * b, a.Y * b);
}
