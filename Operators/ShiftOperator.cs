using System;

namespace Operators
{
    // Shift Operators
    // Used to shift bits left or right.
    // Operators: <<, >>

    public class ShiftOperator
    {
        public static void Run()
        {
            int number = 8;

            Console.WriteLine("Original Value : " + number);
            Console.WriteLine("Left Shift  : " + (number << 1));
            Console.WriteLine("Right Shift : " + (number >> 1));
        }
    }
}