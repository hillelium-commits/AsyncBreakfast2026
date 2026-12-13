using System;
using System.Diagnostics;
using System.Threading;

class Breakfast
{

    static void Main()
    {
        Stopwatch timer = Stopwatch.StartNew();

        PrepareIngredients();
        MakeToast();
        HeatWater();
        PrepareDrink();

        timer.Stop();
        Console.ForegroundColor = ConsoleColor.White;
        Console.BackgroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"breakfast took {timer.Elapsed.TotalSeconds:0.0} seconds");
        Console.ResetColor();
    }
public static void MakeBreakfast()
	{
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkBlue;
		
        Console.WriteLine("Breakfast started");
		Console.ResetColor();
		
		PrepareIngredients();
		MakeToast();
		HeatWater();
		PrepareDrink();
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkBlue;
		Console.WriteLine("Breakfast ready");
        Console.ResetColor();
	}
	static void PrepareIngredients()
    {
        Console.WriteLine("ingredients");
        Thread.Sleep(2000);
    }

    static void MakeToast()
    {
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkRed;
		Console.WriteLine("toast started");
		Console.ResetColor();
		
        Thread.Sleep(3000);
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkRed;
		Console.WriteLine("toast ready");
		Console.ResetColor();
	}

	static void HeatWater()
	{
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkMagenta;
		Console.WriteLine("water started");
		Console.ResetColor();
		Thread.Sleep(2000);
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkMagenta;
		Console.WriteLine("water ready");
		Console.ResetColor();
	}

    static void PrepareDrink()
    {
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkCyan;
		Console.WriteLine("drink started");
		Console.ResetColor();
		Thread.Sleep(1000);
		Console.ForegroundColor = ConsoleColor.White;
		Console.BackgroundColor = ConsoleColor.DarkCyan;
		Console.WriteLine("drink ready");
		Console.ResetColor();
	}
}
