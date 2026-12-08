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
    long start = Convert.ToInt64(input[1].Split(' ').Last());
    long length = Convert.ToInt64(input[2].Split(' ').Last());
    start += 100000000000000;

    for (long i = start; i < start + length; i++) {
        result += GetChar(seed, i);
    }

    Console.WriteLine($"Result: {result}");
}

static char GetChar(string seed, long n) {
    while (n > seed.Length) {
        long extra = n - seed.Length;
        // Hurray for the quadratic formula:
        //  1+2+...+n = n(n+1)/2
        //  n(n+1)/2 >= extra
        //  n = (-1 + sqrt(1 + 8*extra))/2

        long step = (long)Math.Ceiling(
            (Math.Sqrt(1.0 + 8.0 * extra) - 1) / 2
        );

        long beforeStep = seed.Length + step * (step - 1) / 2;
        n = beforeStep + 2 * step - n;
    }

    return seed[(int)n - 1];
}