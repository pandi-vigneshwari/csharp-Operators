using System;

namespace Operators
{
    // Arithmetic Operators
    // Used to perform mathematical calculations.
    // Operators: +, -, *, /, %

    public class ArithmeticOperator
    {
        public static void Run()
        {
            int a = 20;
            int b = 10;

            Console.WriteLine("First Number  : " + a);
            Console.WriteLine("Second Number : " + b);

            Console.WriteLine("Addition       : " + (a + b));
            Console.WriteLine("Subtraction    : " + (a - b));
            Console.WriteLine("Multiplication : " + (a * b));
            Console.WriteLine("Division       : " + (a / b));
            Console.WriteLine("Modulus        : " + (a % b));
        }
    }
}