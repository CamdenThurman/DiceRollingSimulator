using System;

public class DiceRoller
{
    private Random random;

    public DiceRoller()
    {
        random = new Random();
    }


    public int[] SimulateRolls(int numberOfRolls)
    {
        // Array to store counts: index 0 = sum 2, index 1 = sum 3, ..., index 10 = sum 12
        int[] results = new int[11];

        // Roll the dice the specified number of times
        for (int i = 0; i < numberOfRolls; i++)
        {
            // Roll two 6-sided dice
            int die1 = random.Next(1, 7); // Random number between 1 and 6
            int die2 = random.Next(1, 7);
            
            int sum = die1 + die2;
            
            // Increment the count for this sum
            // Sum 2 is at index 0, sum 3 is at index 1, ..., sum 12 is at index 10
            results[sum - 2]++;
        }

        return results;
    }
}
