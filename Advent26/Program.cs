using Advent26.Days;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddKeyedScoped<IDay, Day01>(1);
services.AddKeyedScoped<IDay, Day02>(2);
services.AddKeyedScoped<IDay, Day03>(3);
services.AddKeyedScoped<IDay, Day04>(4);

var days = services
    .Where(s => s.IsKeyedService && s.ServiceType == typeof(IDay) && s.ServiceKey is int)
    .Select(s => (int)s.ServiceKey!)
    .ToList();

int selection = days.Last();

Console.CursorVisible = false;
while (true)
{
    Clear();
    Console.WriteLine("Use arrow keys or W/S to navigate, Enter to select.");
    foreach (var day in days)
    {
        if (selection == day)
        {
            Console.WriteLine($"-> [Day {day:D2}]");
        }
        else
        {
            Console.WriteLine($"    Day {day:D2}");
        }
    }

    var key = Console.ReadKey(true);
    if (key.Key is ConsoleKey.UpArrow or ConsoleKey.W)
    {
        selection--;
        if (selection < days.First())
        {
            selection = days.Last();
        }
    }
    else if (key.Key is ConsoleKey.DownArrow or ConsoleKey.S)
    {
        selection++;
        if (selection > days.Last())
        {
            selection = days.First();
        }
    }
    else if (key.Key == ConsoleKey.Enter)
    {
        break;
    }
}

Clear($"Day {selection:D2}");
Console.CursorVisible = true;

using var provider = services.BuildServiceProvider();

var pickedDay = provider.GetKeyedService<IDay>(selection);
if (pickedDay is null)
{
    Console.WriteLine($"Day {selection:D2} is not implemented yet.");
    return;
}

var result = await pickedDay.RunAsync();

Console.WriteLine(result);

static void Clear(string? title = null)
{
    Console.Clear();
    Console.SetCursorPosition(0, 0);

    var header = "Advent of Code 2026";
    if (title is not null)
    {
        header += $" - {title}";
    }

    Console.WriteLine(header);
    Console.WriteLine(new string('=', header.Length));
}