using System.Diagnostics;

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void Run(string[] input) {
    var result = 0L;

    foreach (var barcode in input) {
        
        var totalLength = barcode.Length;

        for (int len = Math.Max(barcode.Where(c => c != '?').Distinct().Count(), 1); len <= totalLength; len++) {

            var values = new char[len];
            bool valid = true;

            for (int index = 0; index < barcode.Length; index++) {
                char color = barcode[index];
                if (color == '?') continue;

                int slot = index % len;
                if (values[slot] != '\0' && values[slot] != color) {
                    valid = false;
                    break;
                }

                values[slot] = color;
            }

            if (valid) {
                // Found the shortest valid pattern
                // Console.WriteLine("Pattern {1}: Instructions {0}", len, new string(values));
                result += len;
                break;
            }
        }
    }

    Console.WriteLine($"Result: {result}");
}