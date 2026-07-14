using System;

namespace Operators
{
    // Bitwise Operators
    // Used to perform operations on binary values.
    // Operators: &, |, ^, ~

    public class BitwiseOperator
    {
        public static void Run()
        {
            int a = 5;
            int b = 3;

            Console.WriteLine("a & b : " + (a & b));
            Console.WriteLine("a | b : " + (a | b));
            Console.WriteLine("a ^ b : " + (a ^ b));
            Console.WriteLine("~a    : " + (~a));
        }
    }
}