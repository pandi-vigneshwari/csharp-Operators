using System;

namespace Operators
{
    // Unary Operators
    // Used to increase, decrease, or negate a value.
    // Operators: ++, --, -

    public class UnaryOperator
    {
        public static void Run()
        {
            int number = 10;

            Console.WriteLine("Original Value : " + number);

            number++;
            Console.WriteLine("After Increment : " + number);

            number--;
            Console.WriteLine("After Decrement : " + number);

            Console.WriteLine("Negative Value : " + (-number));
        }
    }
}