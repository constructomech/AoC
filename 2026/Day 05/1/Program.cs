using System.Diagnostics;

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void Run(string[] input) {
    var result = 0L;
    // Example: [9][oct][bksp]

    var resultValues = new HashSet<int>();
    List<string> pattern = [.. input[0].Split('[', ']').Where(s => !string.IsNullOrWhiteSpace(s))];

    resultValues.Add(0);
    foreach (var permutation in Enumerable.Range(1, 3)
        .SelectMany(count => GetPermutations(pattern, count))) {

        // Console.Write(string.Concat(permutation));

        string patternResult = "0";
        foreach (var token in permutation) {

            switch (token) {
                case string digit when int.TryParse(token, out var number): 
                    if (patternResult == "0") {
                        patternResult = digit;
                    }
                    else {
                        patternResult += digit;
                    }
                    break;

                case var value when value.StartsWith('*'):
                    int multiplicand = Convert.ToInt32(value[1..]);
                    int left = Convert.ToInt32(patternResult);
                    patternResult = (left * multiplicand).ToString();
                    break;

                case var value when value.StartsWith('/'):
                    int divisor = Convert.ToInt32(value[1..]);
                    left = Convert.ToInt32(patternResult);
                    patternResult = (left / divisor).ToString();
                    break;

                case var value when value.Contains("->"):
                    var sides = value.Split("->");
                    patternResult = patternResult.Replace(sides[0], sides[1]);
                    break;

                case "oct":
                    var dig = Convert.ToInt32(patternResult);
                    patternResult = Convert.ToString(dig, 8);
                    break;

                case "bksp":
                    if (patternResult.Length == 1) {
                        patternResult = "0";
                    }
                    else {
                        patternResult = patternResult[..(patternResult.Length - 1)];
                    }
                    break;
            }
        }

        // Console.WriteLine(": {0}", patternResult);

        resultValues.Add(Convert.ToInt32(patternResult));
    }

    var temp = resultValues.ToArray();

    result = resultValues.Sum();


    Console.WriteLine($"Result: {result}");
}

// PERMUTATIONS

static IEnumerable<IEnumerable<T>> GetPermutations<T>(IEnumerable<T> items, int count) {
    var i = 0;
    foreach(var item in items) {
        if(count == 1) {
            yield return new T[] { item };
        }
        else {
            foreach(var result in GetPermutations(items, count - 1)) {
                yield return new T[] { item }.Concat(result);
            }
        }
        i++;
    }
}
