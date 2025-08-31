using System;

public class Program
{
    public static void Main()
    {
        // Create a variable called numberOfValues which will store the number of values the user would like to enter
        int numberOfValues = ReadInteger("How many values would you like to store? ");
        
        // Create an array of doubles, with a size of numberOfValues
        double[] values = new double[numberOfValues];
        
        // Loop over each element in values, and populate the array
        for (int i = 0; i < values.Length; i++)
        {
            values[i] = ReadDouble($"Enter value {i + 1}: ");
        }
        
        // Using a for loop, iterate over each element in values, and write out each element to the console
        Console.WriteLine("\nAll values entered:");
        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"Value {i + 1}: {values[i]}");
        }
        
        // Sum all the values and write that out to the console
        double sum = 0;
        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }
        
        Console.WriteLine($"\nSum of all values: {sum}");
        Console.WriteLine($"Average of all values: {sum / values.Length:F2}");
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
    
    // Method to read integers from user input
    public static int ReadInteger(string prompt)
    {
        int value;
        while (true)
        {
            Console.Write(prompt);
            try
            {
                value = Convert.ToInt32(Console.ReadLine());
                if (value > 0)
                {
                    return value;
                }
                else
                {
                    Console.WriteLine("Please enter a positive number greater than 0.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number too large. Please enter a smaller number.");
            }
        }
    }
    
    // Method to read doubles from user input
    public static double ReadDouble(string prompt)
    {
        double value;
        while (true)
        {
            Console.Write(prompt);
            try
            {
                value = Convert.ToDouble(Console.ReadLine());
                return value;
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number too large. Please enter a smaller number.");
            }
        }
    }
}