using System;

namespace dice_assignment;

public class diceroll
{
    public int[] RollDice(int numRolls)
    {
        //Creates an array that will store the results. Goes to 13 to simplify logic i.e. results[4] = total count of 4s
        int[] results = new int[13];
        
        //Creates a random generator
        Random rand = new Random();

        //Loop that goes through the number of times indicated by the user
        //Selects random numbers for both dice and adds them together, and then adds 1 to the correct spot in the array
        for (int i = 0; i < numRolls; i++)
        {
            int die1 = rand.Next(1, 7);
            int die2 = rand.Next(1, 7);

            int total = die1 + die2;
            results[total]++;
        }

        return results;
    }
}