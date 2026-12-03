using System.Diagnostics;

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void Run(string[] input) {
    var result = 0L;
    var board = FixedBoard<char>.FromString(input);

    var rotations = new List<(int forward, int right)>();
    for (int forwardDir = 1; forwardDir < Math.Max(board.Width, board.Height); forwardDir++) {
        for (int rightDir = 0; rightDir < Math.Max(board.Width, board.Height); rightDir++) {
            rotations.Add((forwardDir, rightDir));
        }
    }

    board.ForEachCell((x, y, c) => {
        if (c == '#') {
            foreach (var (forward, right) in rotations) {
                var pos2 = new Vec2(x + forward, y + right);
                if (!board.IsInBounds(pos2)) continue;
                var pos3 = new Vec2(pos2.X - right, pos2.Y + forward);
                if (!board.IsInBounds(pos3)) continue;
                var pos4 = new Vec2(pos3.X - forward, pos3.Y - right);
                if (!board.IsInBounds(pos4)) continue;

                if (board[pos2] == '#' && board[pos3] == '#' && board[pos4] == '#') {
                    result++;
                }
            }
        }
    });

    Console.WriteLine($"Result: {result}");
}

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