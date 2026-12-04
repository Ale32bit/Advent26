using System;

namespace Advent26.Days;

public class Day04 : IDay
{
    public const char Missing = '?';

    public async Task<string> RunAsync()
    {
        var lines = await File.ReadAllLinesAsync("Input/day04.txt");
        var barcodes = ReadBarcodes(lines);

        var total = 0;
        foreach (var barcode in barcodes)
        {
            var pattern = Resolve(barcode, out var insts);
            total += insts;
        }

        var bigLine = string.Join("", lines);
        var bigBarcode = ReadBarcodes([bigLine]);

        var bigPattern = Resolve(bigBarcode.First(), out var bigInsts);
        return $"Total instructions: {total}\nSingle big barcode: {bigInsts}";
    }

    public List<Barcode> ReadBarcodes(string[] lines)
    {
        var barcodes = new List<Barcode>();
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var barcode = new Barcode(line, line.Length, line.Count(q => q == Missing));
            barcodes.Add(barcode);
        }
        return barcodes;
    }

    public string Resolve(Barcode barcode, out int instructions)
    {
        if (barcode.Known == 0)
        {
            instructions = 1;
            return "r";
        }

        instructions = barcode.Length;
        var code = barcode.Code;

        for (int k = 1; k < code.Length; k++)
        {
            var cols = code.Chunk(k).Select(q => new string(q)).ToArray();
            if (!ColumnsMatch(cols))
            {
                continue;
            }

            code = Merge(cols);
            instructions = k;
            break;
        }

        var known = GetKnownChars(barcode.Code);
        code = code.Replace(Missing, known.First());
        return code[..Math.Min(barcode.Length, code.Length)];
    }

    public static char[] GetKnownChars(string code)
    {
        return code.Where(q => q != Missing).Distinct().ToArray();
    }

    public static bool ColumnsMatch(string[] strs)
    {
        var size = strs.First().Length;
        for (int i = 0; i < size; i++)
        {
            var ch = Missing;
            foreach (var str in strs)
            {
                if (i >= str.Length)
                {
                    continue;
                }

                var cell = str[i];

                if (cell != Missing && cell != ch)
                {
                    if (ch == Missing)
                    {
                        ch = cell;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        return true;
    }

    public static string Merge(string[] strs)
    {
        var size = strs.First().Length;
        var pattern = new string(Missing, size).ToArray();
        for (int i = 0; i < size; i++)
        {
            foreach (var str in strs)
            {
                if (i >= str.Length)
                    continue;

                if (str[i] != Missing)
                {
                    pattern[i] = str[i];
                }
            }
        }

        return new string(pattern);
    }

    public record Barcode(string Code, int Length, int Unknown)
    {
        public int Known => Length - Unknown;
    }
}
