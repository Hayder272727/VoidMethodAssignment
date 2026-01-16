using System;

namespace VoidMethodAssignment
{
    // This class contains a method that performs a math operation
    class MathOperations
    {
        // This void method takes two integer parameters
        public void DoMath(int number1, int number2)
        {
            // Perform a math operation on the first number (example: multiply by 3)
            int result = number1 * 3;

            // Display the result of the math operation on the first number
            Console.WriteLine("Result of the math operation on the first number: " + result);

            // Display the second number to the screen
            Console.WriteLine("The second number is: " + number2);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Instantiate the MathOperations class
            MathOperations mathOps = new MathOperations();

            // Call the method by passing in two numbers normally
            mathOps.DoMath(4, 12);

            // Call the method again using named parameters
            mathOps.DoMath(number1: 6, number2: 25);

            // Keep the console window open until the user presses Enter
            Console.ReadLine();
        }
    }
}
