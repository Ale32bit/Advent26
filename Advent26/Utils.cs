using System;

namespace Advent26;

public static class Utils
{
    public static IEnumerable<string> Lines(string input)
    {
        return input.Split(["\r\n", "\r", "\n"], StringSplitOptions.None);
    }

    public static int Multiply(IEnumerable<int> numbers)
    {
        var answer = 1;
        foreach (var number in numbers)
        {
            answer *= number;
        }

        return answer;
    }
}
