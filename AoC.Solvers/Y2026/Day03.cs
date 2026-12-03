using System.Data;
using Azure.Storage.Files.Shares.Models;

namespace AoC.Solvers.Y2026;

public class Day03 : IDay
{
    public Day03(string input) => Input = input;
    public string Output => throw new NotImplementedException();

    private string Input { get; set; }
    private record Tree(int Id, int Row, int Col);

    public int Star1()
    {
        var trees = Input.Split(Environment.NewLine).Index().SelectMany(row =>
        {
            return row.Item.Index().Where(t => t.Item == '#').Select((p) => (row.Index, p.Index));
        }).Index().Select(t => new Tree(t.Index, t.Item.Item1, t.Item.Item2)).ToDictionary(key => (key.Row, key.Col), v => v);

        return trees.Sum(p => CountSquares(p.Value));

        int CountSquares(Tree tree)
        {
            var squareSizes = trees.Where(t => t.Value.Row == tree.Row && t.Value.Col > tree.Col)
            .Select(t => t.Value.Col - tree.Col);

            return squareSizes.Count(p =>
                trees.ContainsKey((tree.Row, tree.Col + p)) &&
                trees.ContainsKey((tree.Row, tree.Col + p)) &&
                trees.ContainsKey((tree.Row + p, tree.Col + p)) &&
                trees.ContainsKey((tree.Row + p, tree.Col)));
        }
    }

    public int Star2()
    {
        var trees = Input.Split(Environment.NewLine).Index().SelectMany(row =>
        {
            return row.Item.Index().Where(t => t.Item == '#').Select((p) => (row.Index, p.Index));
        }).Index().Select(t => new Tree(t.Index, t.Item.Item1, t.Item.Item2)).ToDictionary(key => (key.Row, key.Col), v => v);

        HashSet<string> foundSquares = [];
        return trees.Sum(t => CountSquares(t.Value));

        int CountSquares(Tree tree)
        {
            var squareSizes = trees.Where(t => t.Value.Row >= tree.Row && t.Value.Col >= tree.Col)
            .Select(t => (tree, row: t.Value.Row - tree.Row, col: t.Value.Col - tree.Col));

            List<List<Tree>> validSquaresToTree = [.. squareSizes.Skip(1).Select(p =>
            {
                var t1 = tree;
                if(trees.TryGetValue((t1.Row + p.row, t1.Col + p.col), out var t2) &&
                    trees.TryGetValue((t2.Row + p.col, t2.Col - p.row), out var t3) &&
                    trees.TryGetValue((t3.Row - p.row, t3.Col - p.col), out var t4))
                    return new List<Tree>{t1, t2, t3, t4};
                else
                    return [];
            }).Where(t => t.Count > 0)];

            var uniqueSquares = validSquaresToTree.Select(s =>
            {
                var id = string.Join(',', s.Select(t => t.Id).OrderBy(t => t));
                return (id, copy: foundSquares.Contains(id));
            }).ToList();

            foreach (var (id, copy) in uniqueSquares.Where(t => t.copy is false))
            {
                foundSquares.Add(id);
            }

            return uniqueSquares.Count(p => !p.copy);
        }
    }
}
