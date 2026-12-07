using Microsoft.Z3;
using System.Diagnostics;

var watch = Stopwatch.StartNew();
var input = File.ReadAllLines("input.txt");
Run(input);
watch.Stop();
Console.WriteLine($"Completed in {watch.ElapsedMilliseconds}ms");

void Run(string[] input) {
    using var context = new Context();
    using var solver = context.MkSolver();
    var points = new Dictionary<string, (RealExpr X, RealExpr Y)>();

    foreach (var line in input) {
        var parts = line.Split(' ');
        var point = AddPoint(parts[0]);
        BoolExpr xConstraint;
        BoolExpr yConstraint;
        switch (parts) {
            case [_, "is", "at", var position]:
                var coordinates = ParsePosition(position);
                xConstraint = context.MkEq(point.X, context.MkReal(coordinates.X));
                yConstraint = context.MkEq(point.Y, context.MkReal(coordinates.Y));
                break;
            case [_, "is", var offset, "from", var reference] when IsName(reference):
                var delta = ParsePosition(offset);
                var referencePoint = AddPoint(reference);
                xConstraint = context.MkEq(point.X, context.MkAdd(referencePoint.X, context.MkReal(delta.X)));
                yConstraint = context.MkEq(point.Y, context.MkAdd(referencePoint.Y, context.MkReal(delta.Y)));
                break;
            case [_, "is", "between", var first, "and", var second] when IsName(first) && IsName(second):
                var firstPoint = AddPoint(first);
                var secondPoint = AddPoint(second);
                xConstraint = context.MkEq(context.MkMul(context.MkReal(2), point.X), context.MkAdd(firstPoint.X, secondPoint.X));
                yConstraint = context.MkEq(context.MkMul(context.MkReal(2), point.Y), context.MkAdd(firstPoint.Y, secondPoint.Y));
                break;
            default:
                throw new FormatException($"Invalid rule: {line}");
        }

        // Add the x and y constrainst to the solver
        solver.Assert(xConstraint, yConstraint);
    }

    var target = AddPoint("X");
    var status = solver.Check();

    if (solver.Model.Evaluate(target.X, true) is not RatNum x || solver.Model.Evaluate(target.Y, true) is not RatNum y)
        throw new InvalidOperationException("Z3 did not return rational coordinates for X.");

    Console.WriteLine($"Result: {x},{y}");

    (RealExpr X, RealExpr Y) AddPoint(string name) {
        if (!points.TryGetValue(name, out var point)) {
            point = (context.MkRealConst($"{name}_x"), context.MkRealConst($"{name}_y"));
            points.Add(name, point);
        }
        return point;
    }
}

static bool IsName(string name) => name.Length > 0 && name.All(c => c is >= 'A' and <= 'Z');

static (int X, int Y) ParsePosition(string position) {
    var parts = position.Split(',');
    return (Convert.ToInt32(parts[0]), Convert.ToInt32(parts[1]));
}
