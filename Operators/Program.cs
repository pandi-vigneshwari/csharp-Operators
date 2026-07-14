using System;
using System.Numerics;

namespace Operators
{
    // Operators in C#
    // This program demonstrates different types of operators
    // with simple examples for beginners.

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== OPERATORS IN C# ==========");

            Console.WriteLine("\n1. Arithmetic Operators");
            ArithmeticOperator.Run();

            Console.WriteLine("\n-------------------------------------");

            Console.WriteLine("\n2. Assignment Operators");
            AssignmentOperator.Run();

            Console.WriteLine("\n-------------------------------------");

            Console.WriteLine("\n3. Comparison Operators");
            ComparisonOperator.Run();

            Console.WriteLine("\n-------------------------------------");

            Console.WriteLine("\n4. Logical Operators");
            LogicalOperator.Run();

            Console.WriteLine("\n-------------------------------------");

            Console.WriteLine("\n5. Unary Operators");
            UnaryOperator.Run();

            Console.WriteLine("\n-------------------------------------");

            Console.WriteLine("\n6. Ternary Operator");
            TernaryOperator.Run();

            Console.WriteLine("\n-------------------------------------");

            Console.WriteLine("\n7. Bitwise Operators");
            BitwiseOperator.Run();

            Console.WriteLine("\n-------------------------------------");

            Console.WriteLine("\n8. Shift Operators");
            ShiftOperator.Run();

            Console.WriteLine("\n-------------------------------------");

            Console.WriteLine("\nProgram Completed Successfully.");

            Console.ReadKey();
        }
    }
}