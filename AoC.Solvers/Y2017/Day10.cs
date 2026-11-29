namespace AoC.Solvers.Y2017;

public class Day10: IDay
{
    public Day10(string input) => Input = input;
    public string Output => _output;
    private string _output = "";

    private string Input {get; set;}

    public int Star1()
    {
        var list = Enumerable.Range(0, 256).ToArray();

        var intput = Input.Split(',').Select(int.Parse).ToArray();
        var position = 0;
        for(int skipsize = 0; skipsize < Input.Length; skipsize++ )
        {
            var length = Input[skipsize];
            var indexes = Enumerable.Range(0, length).Select(p => (position + p) % list.Length).ToArray();
            var revIndexes = indexes.Reverse().ToArray();

            for(var k = 0; k < indexes.Length/2; k++)
            {
                var t = list[indexes[k]];
                list[indexes[k]] = list[revIndexes[k]];
                list[revIndexes[k]] = t;
            }
            position = (position + length + skipsize) % list.Length;
        }
        return list.Take(2).Aggregate(1,(p,a) => p*a);
    }

    public int Star2()
    {
        var list = Enumerable.Range(0, 256).ToArray();
        int[] input = [..Input.ToCharArray().Select(p => (int)p), 17, 31, 73, 47, 23];
        var position = 0;
        var skipsize = 0;
        for(int round = 0; round < 64; round++)
        {
            for(int i = 0; i < input.Length; i++ )
            {
                var length = input[i];
                var indexes = Enumerable.Range(0, length).Select(p => (position + p) % list.Length).ToArray();
                var revIndexes = indexes.Reverse().ToArray();

                for(var k = 0; k < indexes.Length/2; k++)
                {
                    var t = list[indexes[k]];
                    list[indexes[k]] = list[revIndexes[k]];
                    list[revIndexes[k]] = t;
                }
                position = (position + length + skipsize) % list.Length;
                skipsize++;
            }
        }

        _output = string.Concat(list.Chunk(16).Select(t => t.Skip(1).Aggregate(t.First(),(a,b) => a^b)).ToList().Select(p => p.ToString("x2")));

        return -1;
    }
}
