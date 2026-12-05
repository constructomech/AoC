using System.Diagnostics;

Stopwatch watch = new Stopwatch();
watch.Start();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");


void AddToken(HashSet<int> results, string input, List<string> tokens, HashSet<string> visitied) {
    if (!visitied.Add(input)) return;

    foreach (var token in tokens) {
        var result = processsToken(input, token);
        if (result.Length <= 4) {
            results.Add(Convert.ToInt32(result));
            AddToken(results, result, tokens, visitied);
        }
    }
}

string processsToken(string input, string token) {
    switch (token) {
        case string digit when int.TryParse(token, out var number): 
            if (input == "0") {
                input = digit;
            }
            else {
                input += digit;
            }
            break;

        case var value when value.StartsWith('*'):
            int multiplicand = Convert.ToInt32(value[1..]);
            int left = Convert.ToInt32(input);
            input = (left * multiplicand).ToString();
            break;

        case var value when value.StartsWith('/'):
            int divisor = Convert.ToInt32(value[1..]);
            left = Convert.ToInt32(input);
            input = (left / divisor).ToString();
            break;

        case var value when value.Contains("->"):
            var sides = value.Split("->");
            input = input.Replace(sides[0], sides[1]);
            break;

        case "oct":
            var dig = Convert.ToInt32(input);
            input = Convert.ToString(dig, 8);
            break;

        case "bksp":
            if (input.Length == 1) {
                input = "0";
            }
            else {
                input = input[..(input.Length - 1)];
            }
            break;
    }
    return input;
}


void Run(string[] input) {
    var result = 0L;
    List<string> tokens = [.. input[0].Split('[', ']').Where(s => !string.IsNullOrWhiteSpace(s))];

    var resultValues = new HashSet<int> { 0 };

    var visited = new HashSet<string>();

    AddToken(resultValues, "0", tokens, visited);

    var temp = resultValues.ToArray();

    result = resultValues.Sum();


    Console.WriteLine($"Result: {result}");
}