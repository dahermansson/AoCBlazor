namespace AoC.Solvers.Y2026;

public class Day02: IDay
{
    public Day02(string input) => Input = input;
    public string Output => throw new NotImplementedException();

    private string Input {get; set;}

    private string waypoints = "roygbv";

    public int Star1()
    {
        
        var t = Input.Aggregate((distance: 0, prev: 'r'), (current, next) =>
        {
            if(current.prev == next)
                return current with{ distance = current.distance + 6};
                        
            var distance = waypoints.IndexOf(next) - waypoints.IndexOf(current.prev);
            return (current.distance + (distance < 0 ? 6 + distance : distance), next);
        });

        
        return t.distance;
    }

    public int Star2()
    {
        char[] program = [
            ..Input.Where(t => t == 'r'),
            ..Input.Where(t => t == 'v'),
            ..Input.Where(t => t == 'b'),
            ..Input.Where(t => t == 'g'),
            ..Input.Where(t => t == 'y'),
            ..Input.Where(t => t == 'o')];
        
        var t = program.Aggregate((distance: 0, prev: 'r'), (current, next) =>
        {
            if(current.prev == next)
                return current with{ distance = current.distance + 6};
                        
            var distance = waypoints.IndexOf(next) - waypoints.IndexOf(current.prev);
            return (current.distance + (distance < 0 ? 6 + distance : distance), next);
        });

        return t.distance;
    }
}
