using System;


public enum MenuOption
{
    TestName,
    GuessThatNumber,
    Quit
}

public class Program
{
    public static void Main()
    {
        MenuOption userSelection;
        do
        {
            userSelection = ReadUserOption();
            switch (userSelection)
            {
                case MenuOption.TestName:
                    TestName();
                    break;
                case MenuOption.GuessThatNumber:
                    RunGuessThatNumber();
                    break;
                case MenuOption.Quit:
                    System.Console.WriteLine("Good bye!");
                    break;
                default:
                    System.Console.WriteLine("end");
                    break;
                            
              
                        
            }
        }
        while (userSelection != MenuOption.Quit);
    }

    private static int ReadGuess(int min, int max)
    {
        int num;
        do
        {
            System.Console.WriteLine($"Enter your guess between {min} and {max}");
            try
            {
                num = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                num = -1;
            }
        }
        while (num < min || num > max);
        return num;
    }
    public static void RunGuessThatNumber()
    {
        int target;
        int guess;
        int lowestGuess = 1;
        int highestGuess = 100;
        target = new Random().Next(100) + 1;
        System.Console.WriteLine("Guess a number between 1 and 100");
        do
        {
            guess = ReadGuess(lowestGuess, highestGuess);
            if (guess < target)
            {
                System.Console.WriteLine("Too low");
            }
            else if (guess > target)
            {
                System.Console.WriteLine("Too high");
            }
        }

        while (guess != target);
        System.Console.WriteLine("Congratulations! You guessed the  number!");
    }
    public static void TestName()
    {
        string name;
        Console.WriteLine("Please enter your name");
        name = Console.ReadLine();
        Console.WriteLine("Hello");
        if (name.ToLower() == "Andrew")
        {
            Console.WriteLine("Welcome my creator!");
        }
        else
        {
            if (name.ToLower() == "jake")
            {
                Console.WriteLine("Hello jake");
            }
            else
            {
                Console.WriteLine("************");
            }
        }
    }
    public static MenuOption ReadUserOption()
    {
        int option = -1;
        Console.WriteLine("*****************************");
        Console.WriteLine("*      MAIN MENU           *");
        Console.WriteLine("*****************************");
        Console.WriteLine("1 - Run Test Name");
        Console.WriteLine("2 - Play Guess That Number");
        Console.WriteLine("3 - Quit");
        Console.WriteLine("-----------------------------");
        do
        {
            Console.Write("Enter your choice (1-3): ");
            try
            {

                option = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                option = -1;
            }
        }
        while (option > 3 || option < 1);
        return (MenuOption)(option - 1);
    }
}




