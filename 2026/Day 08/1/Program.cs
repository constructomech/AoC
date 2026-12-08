using System.Diagnostics;

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void Run(string[] input) {
    string result = "";

    string seed = input[0].Split(' ')[1];
    int start = Convert.ToInt32(input[1].Split(' ').Last());
    int length = Convert.ToInt32(input[2].Split(' ').Last());

    string generated = seed;
    for (var step = 0; generated.Length < start + length; step++) {
        
        for (var i = step + step; i >= step; i--) {
        
            generated += generated[i];
        }
    }

    result = generated.Substring(start - 1, length);

    Console.WriteLine($"Result: {result}");
}