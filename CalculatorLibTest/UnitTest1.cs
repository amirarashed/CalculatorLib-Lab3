using System;

namespace CalculatorLib
{
    // This class performs basic arithmetic operations
    public class Calculator
    {
        // Adds two numbers
        public double Add(double a, double b)
        {
            return a + b;
        }

        // Subtracts second number from first
        public double Subtract(double a, double b)
        {
            return a - b;
        }

        // Multiplies two numbers
        public double Multiply(double a, double b)
        {
            return a * b;
        }

        // Divides first number by second
        // Throws exception if dividing by zero
        public double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException();

            return a / b;
        }
    }
}