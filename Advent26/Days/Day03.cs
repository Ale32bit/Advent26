using System;
using System.Drawing;
using System.Numerics;

namespace Advent26.Days;

public class Day03 : IDay
{
    public enum Tile
    {
        Ground,
        Tree,
    }

    public async Task<string> RunAsync()
    {
        await TestRuns1();
        await TestRuns2();

        var data = await File.ReadAllTextAsync("Input/day03.txt");
        var map = new TileMap(data);
        var squares = CountSquares(map);
        var diagonalSquares = CountSquarePoints(map);

        return $"Squares: {squares}; Including diagonal: {diagonalSquares}";
    }

    public int CountSquares(TileMap map)
    {
        int squares = 0;
        for (int y = 0; y < map.Length; y++)
        {
            for (int x = 0; x < map.Length; x++)
            {
                if (map.Get(x, y) == Tile.Tree) // top left
                {
                    var sideLength = 0;
                    for (var tx = x + 1; tx < map.Length; tx++)
                    {
                        sideLength++;
                        // top right, bottom left, bottom right
                        if (map.Get(tx, y) == Tile.Tree && map.Get(x, y + sideLength) == Tile.Tree && map.Get(x + sideLength, y + sideLength) == Tile.Tree)
                        {
                            squares++;
                        }
                    }
                }
            }
        }

        return squares;
    }

    public int CountSquarePoints(TileMap map)
    {
        return CountSquarePoints(map.GetTrees());
    }

    public int CountSquarePoints(List<Vector2> points)
    {
        var squares = 0;

        // scale to keep midpoints as ints
        points = points.Select(p => p * 2).ToList();
        var set = new HashSet<Vector2>(points);

        for (int i = 0; i < points.Count; i++)
        {
            var pointA = points[i];
            for (int j = i + 1; j < points.Count; j++)
            {
                var pointC = points[j];
                if (pointC == pointA) continue;

                var midpoint = new Vector2(
                    (pointA.X + pointC.X) / 2,
                    (pointA.Y + pointC.Y) / 2
                );

                var dx = (pointC.X - pointA.X) / 2;
                var dy = (pointC.Y - pointA.Y) / 2;

                var pointB = new Vector2(
                    midpoint.X - dy,
                    midpoint.Y + dx
                );

                var pointD = new Vector2(
                    midpoint.X + dy,
                    midpoint.Y - dx
                );

                if (set.Contains(pointB) && set.Contains(pointD))
                {
                    squares++;
                }
            }
        }
        
        return squares / 2;
    }

    public async Task TestRuns1()
    {
        var testsPath = "Input/tests/day03/1";
        var files = Directory.GetFiles(testsPath);
        foreach (var file in files)
        {
            var fileContent = await File.ReadAllTextAsync(file);
            var reader = new StringReader(fileContent);
            var count = int.Parse(await reader.ReadLineAsync() ?? throw new InvalidOperationException($"Test file {file} is empty!"));
            var map = new TileMap(await reader.ReadToEndAsync());

            var countedSquares = CountSquares(map);
            if (countedSquares != count)
            {
                throw new InvalidOperationException($"Test file {file} failed! Expected {count} squares, got {countedSquares} squares");
            }
        }
    }

    public async Task TestRuns2()
    {
        var testsPath = "Input/tests/day03/2";
        var files = Directory.GetFiles(testsPath);
        foreach (var file in files)
        {
            var fileContent = await File.ReadAllTextAsync(file);
            var reader = new StringReader(fileContent);
            var count = int.Parse(await reader.ReadLineAsync() ?? throw new InvalidOperationException($"Test file {file} is empty!"));
            var map = new TileMap(await reader.ReadToEndAsync());

            var countedSquares = CountSquarePoints(map);
            if (countedSquares != count)
            {
                throw new InvalidOperationException($"Test file {file} failed! Expected {count} squares, got {countedSquares} squares");
            }
        }
    }

    public class TileMap
    {
        public Tile[] Map { get; init; }
        public int Length { get; init; }

        public TileMap(string data)
        {
            var reader = new StringReader(data);

            int y = 0;

            while (true)
            {
                var line = reader.ReadLine();
                if (string.IsNullOrEmpty(line))
                {
                    break;
                }

                if (Length == 0)
                {
                    Length = line.Length;
                    Map = new Tile[Length * Length];
                }

                int x = 0;
                foreach (var ch in line)
                {
                    switch (ch)
                    {
                        case '#': // tree
                            Set(x, y, Tile.Tree);
                            break;
                        case '.': // ground
                            Set(x, y, Tile.Ground);
                            break;
                    }

                    x++;
                }

                y++;
            }
        }

        public TileMap(int length)
        {
            Map = new Tile[length];
            Length = length;
        }

        public void Set(int x, int y, Tile tile)
        {
            Map[y * Length + x] = tile;
        }

        public Tile Get(int x, int y)
        {
            if (x >= Length || y >= Length)
            {
                return Tile.Ground;
            }

            return Map[y * Length + x];
        }

        public Vector2 FromIndex(int i)
        {
            var x = i % Length;
            var y = i / Length;

            return new Vector2(x, y);
        }

        public TileMap Clone()
        {
            var clone = new TileMap(Length);
            Array.Copy(Map, clone.Map, Map.Length);
            return clone;
        }

        public List<Vector2> GetTrees()
        {
            return Map
                .Select((q, i) => new { Tile = q, Point = FromIndex(i) })
                .Where(q => q.Tile == Tile.Tree)
                .Select(q => q.Point)
                .ToList();
        }

        public void Dump()
        {
            for (int y = 0; y < Length; y++)
            {
                for (int x = 0; x < Length; x++)
                {
                    Console.Write(Get(x, y) == Tile.Tree ? "#" : ".");
                }
                Console.WriteLine();
            }
        }
    }
}
