using System;

namespace CalculatorApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Simple Calculator Demo ===\n");

            var calc1 = new Calculator(10, 5, '+');
            Console.WriteLine($"10 + 5 = {calc1.Execute()}");

            var calc2 = new Calculator(8, 2, '/');
            Console.WriteLine($"8 / 2 = {calc2.Execute()}");

            var calc3 = new Calculator(6, 3, '*');
            Console.WriteLine($"6 * 3 = {calc3.Execute()}");

            var calc4 = new Calculator(9, 4, '-');
            Console.WriteLine($"9 - 4 = {calc4.Execute()}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}