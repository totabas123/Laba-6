using System;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            Console.WriteLine("Результат: " + calc.Add(10, 5));
            Console.ReadKey();
        }
    }
}