using System.Diagnostics;

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void Run(string[] input) {
    var result = 0L;

    var lights = new Dictionary<int, List<int>>();

    foreach (var line in input)
    {
        var parts = line.Split('-');
        var id = Convert.ToInt32(parts[0]);

        lights.TryGetValue(id, out var conntectedLights);
        if (conntectedLights == null) {
            conntectedLights = new List<int>();
            lights.Add(id, conntectedLights);
        }

        var list = parts[1].Split(',').Select(s => Convert.ToInt32(s));
        conntectedLights.InsertRange(0, list);

        // Reverse pointers
        foreach (var cid in list)
        {
            lights.TryGetValue(cid, out conntectedLights);
            if (conntectedLights == null) {
                conntectedLights = new List<int>();
                lights.Add(cid, conntectedLights);
            }
            conntectedLights.Add(id);
        }
    }

    // BFS from one corner to a second one.
    var corner = lights.First(kvp => kvp.Value.Count == 2);

    var visited = new HashSet<int>() { corner.Key };
    var q = new Queue<Path>();
    q.Enqueue(new Path() { Id = corner.Key });

    Path end = null;
    while (q.Count > 0) {
        var current = q.Dequeue();

        if (lights[current.Id].Count == 2 && current.Id != corner.Key)
        {
            end = current;
            break;
        }

        foreach (var adjacent in lights[current.Id]) {
            if (!visited.Contains(adjacent)) {
                q.Enqueue(new Path() { Id = adjacent, Depth = current.Depth + 1, Previous = current });
                visited.Add(adjacent);
            }
        }
    }

    visited.Clear();
    var board = new FixedBoard<int>(end.Depth + 1, end.Depth + 1);

    var cur  = end;
    while (cur != null) {
        board[cur.Depth, 0] = cur.Id;
        visited.Add(cur.Id);

        cur = cur.Previous;
    }

    for (var y = 1; y < board.Height; y++) {
        for (var x = 0; x < board.Width; x++) {
            var aboveNodeNeighbors = lights[board[x, y - 1]];
            var nonVisited = aboveNodeNeighbors.Where(id => !visited.Contains(id)).ToList();
            var downId = nonVisited.Single();
            board[x, y] = downId;
            visited.Add(downId);
        }
    }

    result = board[board.Width /2, board.Height / 2];

    Console.WriteLine($"Result: {result}");
}

class Path
{
    public int Id { get; set; }

    public int Depth { get; set; }

    public Path? Previous { get; set; }
}

public class Light
{
    public List<Light> Adjacent = new List<Light>();
}
// VECTORS

public record Vec2 (int X, int Y);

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