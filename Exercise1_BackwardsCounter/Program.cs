using System;

namespace Exercise1_BackwardsCounter
{
    class Program
    {
        static void Main(string[] args)
        {
            if (args.Length != 2)
            {
                Console.WriteLine("Error: Please provide exactly two integer arguments.");
                Environment.Exit(1);
            }
            if (!int.TryParse(args[0], out int startNumber))
            {
                Console.WriteLine("Error: First argument must be a valid integer.");
                Environment.Exit(1);
            }

            if (!int.TryParse(args[1], out int divisor))
            {
                Console.WriteLine("Error: Second argument must be a valid integer.");
                Environment.Exit(1);
            }
            if (startNumber < 0 || divisor < 0)
            {
                Console.WriteLine("Error: Negative inputs are not allowed.");
                Environment.Exit(1);
            }
            if (startNumber < 2)
            {
                Console.WriteLine("Error: First number must be >= 2.");
                Environment.Exit(1);
            }
            if (divisor == 0)
            {
                Console.WriteLine("Error: Division by zero - second number cannot be 0.");
                Environment.Exit(1);
            }
            if (divisor > startNumber)
            {
                Console.WriteLine("Error: Second number cannot be greater than first number.");
                Environment.Exit(1);
            }

            if (startNumber >= 1000)
            {
                Console.WriteLine("Error: First number must be less than 1000.");
                Environment.Exit(1);
            }
            if (startNumber % divisor != 0)
            {
                Console.WriteLine("Error: First number must be evenly divisible by second number.");
                Environment.Exit(1);
            }
            for (int i = startNumber; i > 0; i--)
            {
                if (i % divisor == 0)
                {
                    Console.Write(i);
                    if (i > divisor) 
                    {
                        Console.Write(" ");
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
