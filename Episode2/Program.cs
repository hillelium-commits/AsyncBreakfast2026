using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

class Toast { }
class Coffee { }


class Kitchen
{
    static async Task Main()
    {
        Stopwatch timer = Stopwatch.StartNew();

        await MakeBreakfast();

        timer.Stop();
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"breakfast took {timer.Elapsed.TotalSeconds:0.0} seconds");
        Console.ResetColor();
    }

    public static async Task MakeBreakfast()
    {
        await PrepareIngredients();
        Task<Toast> tToast = MakeToast();
        Task<Coffee> tCoffee = PrepareDrink();
        Toast toast = await tToast;
        Coffee cofi = await tCoffee;
    }

    static async Task PrepareIngredients()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("ingredients started");
        Console.ResetColor();

        await Task.Delay(2000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("ingredients ready");
        Console.ResetColor();
    }

    static async Task<Toast> MakeToast()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("toast started");
        Console.ResetColor();

        await Task.Delay(3000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("toast ready");
        Console.ResetColor();

        return new Toast();
    }

    static async Task HeatWater()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("water started");
        Console.ResetColor();

        await Task.Delay(2000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("water ready");
        Console.ResetColor();
    }

    static async Task<Coffee> PrepareDrink()
    {
        await HeatWater();

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("drink started");
        Console.ResetColor();

        await Task.Delay(1000);

        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("drink ready");
        Console.ResetColor();

        return new Coffee();
    }
}
