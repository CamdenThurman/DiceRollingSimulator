using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the dice throwing simulator!");

        // Get the number of rolls from the user
        Console.Write("How many dice rolls would you like to simulate? ");
        string? input = Console.ReadLine();

        // Parse the input to an integer
        if (int.TryParse(input, out int numberOfRolls) && numberOfRolls > 0)
        {
            // Create an instance of DiceRoller and simulate the rolls
            DiceRoller diceRoller = new DiceRoller();
            int[] results = diceRoller.SimulateRolls(numberOfRolls);

            // Display the results
            Console.WriteLine("\nDICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numberOfRolls}.");

            // Print histogram for sums 2 through 12
            for (int i = 0; i < results.Length; i++)
            {
                int sum = i + 2; // Convert index to dice sum (2-12)
                int count = results[i];
                
                // Calculate percentage and convert to asterisks (each * = 1%)
                double percentage = (double)count / numberOfRolls * 100;
                int asterisks = (int)Math.Round(percentage);

                // Print the sum and asterisks
                Console.Write($"{sum}: ");
                for (int j = 0; j < asterisks; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nThank you for using the dice throwing simulator. Goodbye!");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a positive integer.");
        }
    }
}
