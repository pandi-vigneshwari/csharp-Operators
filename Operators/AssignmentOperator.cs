using System;

namespace Operators
{
    // Assignment Operators
    // Used to assign or update values.
    // Operators: =, +=, -=, *=, /=, %=

    public class AssignmentOperator
    {
        public static void Run()
        {
            int number = 10;

            Console.WriteLine("Initial Value : " + number);

            number += 5;
            Console.WriteLine("After += 5 : " + number);

            number -= 2;
            Console.WriteLine("After -= 2 : " + number);

            number *= 3;
            Console.WriteLine("After *= 3 : " + number);

            number /= 2;
            Console.WriteLine("After /= 2 : " + number);

            number %= 4;
            Console.WriteLine("After %= 4 : " + number);
        }
    }
}