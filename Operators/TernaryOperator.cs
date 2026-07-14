using System;

namespace Operators
{
    // Ternary Operator
    // Short form of if...else.
    // Operator: ? :

    public class TernaryOperator
    {
        public static void Run()
        {
            Console.Write("Enter Your Age : ");
            int age = int.Parse(Console.ReadLine());

            string result = age >= 18 ? "Eligible to Vote" : "Not Eligible to Vote";

            Console.WriteLine(result);
        }
    }
}