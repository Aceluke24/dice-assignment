// See https://aka.ms/new-console-template for more information

using System;
using dice_assignment;

internal class Program
{
    public static void Main(string[] args)
    {
        //Initial messages
        Console.WriteLine("Welcome to the dice-throwing simulator!");
        Console.WriteLine("How many dice rolls would you like to simulate?");
        
        //Creates variable numRolls that contains how many times you want to roll
        int numRolls = int.Parse(Console.ReadLine());
        Console.WriteLine();

        //Creates a new diceRoller instance of diceroll
        diceroll diceRoller  = new diceroll();
        
        int[] results = diceRoller.RollDice(numRolls);

        //Messages before stars
        Console.WriteLine("Dice Rolling Simulation Results");
        Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
        Console.WriteLine($"Total number of rolls = {numRolls}.");
        Console.WriteLine();

        //Loop that gets the star number for each number 2-12
        for (int i = 2; i <= 12; i++)
        {
            int percentage = (results[i] * 100) / numRolls;
            
            Console.WriteLine($"{i}: ");
            
            //Writes the number of stars
            for (int l = 0; l < percentage; l++)
            {
                Console.Write("*");
            }
            //Goes down to the next line for the next number
            Console.WriteLine();
        }

        Console.WriteLine("Thank you for using the dice-throwing simulator. Goodbye!");
    }
}
