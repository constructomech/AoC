using System.Collections.Immutable;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

var CardinalAdjacent = ImmutableList.Create(Vec2.West, Vec2.North, Vec2.East, Vec2.South);
var DiagonallyAdjacent = ImmutableList.Create(Vec2.NorthWest, Vec2.NorthEast, Vec2.SouthEast, Vec2.SouthWest);
var AllAdjacent = CardinalAdjacent.AddRange(DiagonallyAdjacent);

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void Run(string[] input) {
    var result = 0L;


    var boards = new Dictionary<char, (FixedBoard<char> recursive, FixedBoard<char> mundane)>();

    int index = 0;
    while (index < input.Length) {
        while (index < input.Length && string.IsNullOrWhiteSpace(input[index])) index++;
        if (index == input.Length) break;

        var room = input[index].Split('"')[1].Single();
        index++;
        while (index < input.Length && string.IsNullOrWhiteSpace(input[index])) index++;

        var startRecursive = index;
        while (index < input.Length && !string.IsNullOrWhiteSpace(input[index])) index++;
        var recursive = FixedBoard<char>.FromString(input[startRecursive..index]);

        while (index < input.Length && string.IsNullOrWhiteSpace(input[index])) index++;

        var startMundane = index;
        while (index < input.Length && !string.IsNullOrWhiteSpace(input[index])) index++;
        var mundane = FixedBoard<char>.FromString(input[startMundane..index]);

        boards.Add(room, (recursive, mundane));
    }

    // Now solve each possible input and output for each mundane map
    var mundaneDistances = new Dictionary<(char room, Direction entry, Direction exit), int>();
    foreach (var (room, boardsForRoom) in boards) {
        var board = boardsForRoom.mundane;
        Vec2 FindDoorway(int length, Func<int, Vec2> positionAt) => Enumerable.Range(0, length).Select(positionAt).Single(position => board[position] == '.');

        var doorways = new Dictionary<Direction, Vec2> {
            [Direction.Left] = FindDoorway(board.Height, y => new Vec2(0, y)),
            [Direction.Right] = FindDoorway(board.Height, y => new Vec2(board.Width - 1, y)),
            [Direction.Up] = FindDoorway(board.Width, x => new Vec2(x, 0)),
            [Direction.Down] = FindDoorway(board.Width, x => new Vec2(x, board.Height - 1))
        };

        foreach (var (entry, start) in doorways) {
            var distances = new Dictionary<Vec2, int> { [start] = 0 };
            var queue = new Queue<Vec2>();
            queue.Enqueue(start);

            while (queue.TryDequeue(out var position)) {
                foreach (var offset in CardinalAdjacent) {
                    var next = position + offset;
                    if (!board.IsInBounds(next) || board[next] != '.') continue;
                    if (!distances.TryAdd(next, distances[position] + 1)) continue;
                    queue.Enqueue(next);
                }
            }

            foreach (var (exit, destination) in doorways) {
                mundaneDistances[(room, entry, exit)] = distances.GetValueOrDefault(destination, -1);
            }
        }
    }

    Console.WriteLine($"Result: {result}");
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


// DIRECTION helpers

Direction ParseDirection(char c) {
    return c switch {
        '^' => Direction.Up,
        'v' => Direction.Down,
        '<' => Direction.Left,
        '>' => Direction.Right,
        _ => throw new Exception("Invalid direction")
    };
}

Vec2 OffsetFromDirection(Direction direction) {
    return direction switch {
        Direction.Up => new(0, -1),
        Direction.Down => new(0, 1),
        Direction.Left => new(-1, 0),
        Direction.Right => new(1, 0),
        _ => throw new Exception("Invalid direction")
    };
}

enum Direction { Up, Down, Left, Right }


// COMPARERS 

// For a priority queue optimizing for highest cost
class InverseComparer : IComparer<int> {
    public int Compare(int lhs, int rhs) => rhs.CompareTo(lhs);
}

// For using List<string> as a key in a dictionary or set
class ListComparer<T> : IEqualityComparer<List<T>>
{
    public bool Equals(List<T>? x, List<T>? y) => x == null || y == null ? false : x.SequenceEqual(y);

    public int GetHashCode(List<T> obj) {
        var hashcode = 0;
        foreach (T t in obj) {
            var lineHash = t != null ? t.GetHashCode() : 0;
            hashcode ^= lineHash + BitConverter.ToInt32(_hashSalt) + (hashcode << 6) + (hashcode >> 2);
        }
        return hashcode;
    }

    private static readonly Byte[] _hashSalt = BitConverter.GetBytes(0x9e3779b9);
}


// VECTORS

public record Vec2 (int X, int Y) {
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

    public static Vec2 operator +(Vec2 a, Vec2 b) => new(a.X + b.X, a.Y + b.Y);

    public static Vec2 operator -(Vec2 a, Vec2 b) => new(a.X - b.X, a.Y - b.Y);

    public static Vec2 operator *(Vec2 a, int b) => new(a.X * b, a.Y * b);
}

public record Vec3 (int X, int Y, int Z) {
    public static Vec3 FromString(string s) {
        var parts = s.Split(',');
        return new(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]));
    }

    public double Magnitude { get => Math.Sqrt((long)X * X + (long)Y * Y + (long)Z * Z); }

    public static Vec3 operator +(Vec3 a, Vec3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    public static Vec3 operator -(Vec3 a, Vec3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    public static Vec3 operator *(Vec3 a, int b) => new(a.X * b, a.Y * b, a.Z * b);
}

public class FixedBoard<T> {
    public FixedBoard(int width, int height) => _data = new T[width, height];

    public int Width { get => _data.GetLength(0); }
    public int Height { get => _data.GetLength(1); }

    public Vec2 Extents { get => new Vec2(_data.GetLength(0), _data.GetLength(1)); }
    public T this[int x, int y] { get => _data[x, y]; set => _data[x, y] = value; }
    public T this[Vec2 pos] { get => _data[pos.X, pos.Y]; set => _data[pos.X, pos.Y] = value; }

    public bool IsInBounds(int x, int y) => x >= 0 && y >= 0 && x < this.Width && y < this.Height;
    public bool IsInBounds(Vec2 pos) => pos.X >= 0 && pos.Y >= 0 && pos.X < this.Width && pos.Y < this.Height;

    public void ForEachCell(Action<int, int, T> action) {
        for (var y = 0; y < this.Height; y++) {
            for (var x = 0; x < this.Width; x++) {
                action(x, y, this._data[x, y]);
            }
        }
    }

    public void ForEachCell(Action<Vec2, T> action) {
        for (var y = 0; y < this.Height; y++) {
            for (var x = 0; x < this.Width; x++) {
                action(new Vec2(x, y), this._data[x, y]);
            }
        }
    }

    public void Print(Func<T, char> resovleChar) => Print(resovleChar, null, default(T));
    public void Print(Func<T, char> resovleChar, List<Vec2>? overridePositions, T? overrideValue) {
        for (var y = 0; y < this.Height; y++) {
            for (var x = 0; x < this.Width; x++) {
                char printVal = resovleChar(_data[x, y]);
                if (overridePositions != null && overridePositions.Contains(new Vec2(x, y))) {
                    if (overrideValue == null) throw new ArgumentNullException(nameof(overrideValue));
                    printVal = resovleChar(overrideValue);
                }
                Console.Write(printVal);
            }
            Console.WriteLine();
        }
    }

    private void PopulateBoard(string[] input, Func<Vec2, char, T> transform) {
        for (var y = 0; y < this.Height; y++) {
            for (var x = 0; x < this.Width; x++) {
                this._data[x, y] = transform(new (x, y), input[y][x]);
            }
        }
    }

    public static FixedBoard<char> FromString(string[] input) {
        var board = new FixedBoard<char>(input.Length > 0 ? input[0].Length : 0, input.Length);
        board.PopulateBoard(input, (pos, c) => c);
        return board;
    }

    public static FixedBoard<T> FromString(string[] input, Func<Vec2, char, T> transform) {
        var board = new FixedBoard<T>(input.Length > 0 ? input[0].Length : 0, input.Length);
        board.PopulateBoard(input, transform);
        return board;
    }
    
    private T[,] _data;
}