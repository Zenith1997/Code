using System;
using System.Collections.Generic;

public enum UserOption
{
    NewValue,
    Print,
    Sum,
    Quit
}

public class Program
{
    // Static list of doubles we'll be working with in the program
    private static List<double> _values = new List<double>();
    
    public static void Main()
    {
        UserOption userSelection;
        
        do
        {
            userSelection = ReadUserOption();
            switch (userSelection)
            {
                case UserOption.NewValue:
                    AddNewValue();
                    break;
                case UserOption.Print:
                    Print();
                    break;
                case UserOption.Sum:
                    Sum();
                    break;
                case UserOption.Quit:
                    Console.WriteLine("Goodbye!");
                    break;
            }
        }
        while (userSelection != UserOption.Quit);
    }
    
    // Method to read user option from the menu
    public static UserOption ReadUserOption()
    {
        Console.WriteLine("\n*****************************");
        Console.WriteLine("*        LIST MANAGER       *");
        Console.WriteLine("*****************************");
        Console.WriteLine("1 - Add New Value");
        Console.WriteLine("2 - Print All Values");
        Console.WriteLine("3 - Calculate Sum");
        Console.WriteLine("4 - Quit");
        Console.WriteLine("-----------------------------");
        
        int option;
        do
        {
            Console.Write("Enter your choice (1-4): ");
            if (Int32.TryParse(Console.ReadLine(), out option))
            {
                if (option >= 1 && option <= 4)
                {
                    return (UserOption)(option - 1);
                }
            }
            Console.WriteLine("Invalid input. Please enter a number between 1 and 4.");
        }
        while (true);
    }
    
    // Method to add a new value to the list
    public static void AddNewValue()
    {
        double newValue = ReadDouble("Enter a new value: ");
        _values.Add(newValue);
        Console.WriteLine($"Value {newValue} has been added to the list.");
        Console.WriteLine($"List now contains {_values.Count} values.");
    }
    
    // Method to print all values in the list
    public static void Print()
    {
        if (_values.Count == 0)
        {
            Console.WriteLine("The list is empty. Add some values first!");
            return;
        }
        
        Console.WriteLine("\nAll values in the list:");
        int index = 1;
        foreach (double value in _values)
        {
            Console.WriteLine($"Value {index}: {value}");
            index++;
        }
    }
    
    // Method to calculate and display the sum of all values
    public static void Sum()
    {
        if (_values.Count == 0)
        {
            Console.WriteLine("The list is empty. Add some values first!");
            return;
        }
        
        double sum = 0;
        foreach (double value in _values)
        {
            sum += value;
        }
        
        Console.WriteLine($"\nSum of all values: {sum}");
        Console.WriteLine($"Average of all values: {sum / _values.Count:F2}");
        Console.WriteLine($"Total number of values: {_values.Count}");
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