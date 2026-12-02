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
    var pPos = 0;
    var scan = 0;

    while (true) {
        if (sequence[sPos % sequence.Length] == program[pPos]) {
            result += scan;
            pPos++;
            scan = 0;

            if (pPos == program.Length) goto Done;
        }
        sPos++;
        scan++;
    }
    Done:

    Console.WriteLine($"Result: {result}");
}
