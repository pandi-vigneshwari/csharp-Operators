using System;

namespace Operators
{
    // Comparison Operators
    // Used to compare two values.
    // Returns True or False.

    public class ComparisonOperator
    {
        public static void Run()
        {
            int a = 20;
            int b = 10;

            Console.WriteLine("a == b : " + (a == b));
            Console.WriteLine("a != b : " + (a != b));
            Console.WriteLine("a > b  : " + (a > b));
            Console.WriteLine("a < b  : " + (a < b));
            Console.WriteLine("a >= b : " + (a >= b));
            Console.WriteLine("a <= b : " + (a <= b));
        }
    }
}