using System;

namespace Advent26.Days;

public class Day01() : IDay
{
    // Raw list of parsed IDs
    private List<int> _ids = [];

    // IDs ordered by most frequent to least frequent
    private List<Item> _orderedIds = [];

    public async Task<string> RunAsync()
    {
        var lines = await File.ReadAllLinesAsync("Input/day01.txt");
        _ids = lines.Select(int.Parse).ToList();
        _orderedIds = _ids.GroupBy(n => n)
            .Select(g => new Item(g.Key, g.Count()))
            .OrderByDescending(g => g.Count)
            .ToList();

        var part1Answer = Utils.Multiply(_orderedIds.Take(3).Select(q => q.Number));
        var part2Answer = Utils.Multiply(_orderedIds.TakeLast(3).Select(q => q.Number));

        return $"Part 1: {part1Answer}\nPart 2: {part2Answer}";
    }

    private record Item(int Number, int Count);
}
