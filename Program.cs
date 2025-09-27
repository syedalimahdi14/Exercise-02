// See https://aka.ms/new-console-template for more information
using System;

class FlexibleStats
{
    static void Main(string[] args)
    {
        // Step 1: Initialize count, sum, min, and max.
        int count = 0;
        double sum = 0;
        int min = int.MaxValue;
        int max = int.MinValue;

        Console.WriteLine("Please enter whole numbers. Press Enter on a blank line to finish.");

        // Step 2: Loop to read a line; if empty -> break.
        while (true)
        {
            string? userInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                // Break the loop if the input is empty or whitespace
                break;
            }

            // Step 3: If int.TryParse succeeds: update count/sum and min/max.
            if (int.TryParse(userInput, out int number))
            {
                // Correctly seed min and max with the first valid number
                if (count == 0)
                {
                    min = number;
                    max = number;
                }
                else
                {
                    if (number < min)
                    {
                        min = number;
                    }
                    if (number > max)
                    {
                        max = number;
                    }
                }

                sum += number;
                count++;
            }
            // Step 4: Else: print an error and re-prompt.
            else
            {
                Console.WriteLine("Invalid input. Please enter a whole number.");
            }
        }

        // Step 5: If count > 0: compute avg and print all stats.
        if (count > 0)
        {
            double average = sum / count;
            Console.WriteLine("\n--- Stats ---");
            Console.WriteLine($"Count: {count}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Min: {min}");
            Console.WriteLine($"Max: {max}");
            Console.WriteLine($"Average: {average:F2}"); // :F2 formats to two decimal places
            Console.WriteLine("-------------");
        }
        else
        {
            Console.WriteLine("\nNo valid numbers were entered.");
        }
    }
}
