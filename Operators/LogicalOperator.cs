using System;

namespace Operators
{
    // Logical Operators
    // Used to combine multiple conditions.
    // Operators: &&, ||, !

    public class LogicalOperator
    {
        public static void Run()
        {
            bool a = true;
            bool b = false;

            Console.WriteLine("a && b : " + (a && b));
            Console.WriteLine("a || b : " + (a || b));
            Console.WriteLine("!a     : " + (!a));
        }
    }
}