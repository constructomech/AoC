using System.Diagnostics;

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void Run(string[] input) {
    var result = 0L;

    var sequence = "roygbv";
    var program = input[0];

    var sPos = 0;
    var programCounts = sequence.ToDictionary(color => color, _ => 0);

    foreach (var c in program) {
        programCounts[c]++;
    }

    while (true) {
        if (programCounts.ToArray().Sum(kv => kv.Value) == 0) break;

        char nextColor = '\0';
        for (int dist = sequence.Length; dist >= 0; dist--) {
            nextColor = sequence[(sPos + dist) % sequence.Length];

            if (programCounts[nextColor] > 0) {
                result += dist;
                sPos += dist;
                programCounts[nextColor]--;
                break;
            }
        }
    }

    Console.WriteLine($"Result: {result}");
}