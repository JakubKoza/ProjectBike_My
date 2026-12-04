using System;
using System.Collections.Generic;
using ProjectBike.Console.UINew.Helpers;

namespace ProjectBike.Console.UINew.Core;

public abstract class MenuBase
{
    protected abstract string Title { get; }
    protected abstract Dictionary<char, MenuOption> Options { get; }

    public void Run()
    {
        while (true)
        {
            System.Console.Clear();
            System.Console.ForegroundColor = ConsoleColor.Cyan;
            System.Console.WriteLine($"=== {Title} ===\n");
            System.Console.ResetColor();

            foreach (var kv in Options)
            {
                System.Console.ForegroundColor = ConsoleColor.Yellow;
                System.Console.Write($"[{kv.Key}] ");
                System.Console.ResetColor();
                System.Console.WriteLine(kv.Value.Description);
            }

            System.Console.Write("\nWybierz opcję: ");
            var key = System.Console.ReadKey(intercept: true);
            System.Console.WriteLine();

            if (key.Key == ConsoleKey.Escape)
                return;

            if (!Options.ContainsKey(key.KeyChar))
            {
                System.Console.ForegroundColor = ConsoleColor.Red;
                System.Console.WriteLine("Nieznana opcja.");
                System.Console.ResetColor();
                ConsoleHelpers.Pause();
                continue;
            }

            var option = Options[key.KeyChar];
            if (option.Action == null)
                return;

            try
            {
                option.Action();
            }
            
            catch (ExitMenuException)
            {
                return;
            }
            catch (Exception ex)
            {
                System.Console.ForegroundColor = ConsoleColor.Red;
                System.Console.WriteLine($"Błąd: {ex.Message}");
                System.Console.ResetColor();
                ConsoleHelpers.Pause();
            }
        }
    }
    public class ExitMenuException : Exception { }
}