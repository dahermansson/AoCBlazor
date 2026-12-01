namespace AoC.Solvers.Y2026;

public class Day01: IDay
{
    public Day01(string input) => Input = InputParsers.GetInputLines<int>(input);
    public string Output => throw new NotImplementedException();

    private int[] Input {get; set;}

    public int Star1() => Input
        .GroupBy(p => p).OrderByDescending(t => t.Count())
        .Select(t => t.Key).Take(3)
        .Aggregate(1, (a,b) => a*b);

    public int Star2() => Input
        .GroupBy(p => p).OrderBy(t => t.Count())
        .Select(t => t.Key).Take(3)
        .Aggregate(1, (a,b) => a*b);
}
