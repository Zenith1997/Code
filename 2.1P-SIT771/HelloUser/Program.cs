public class Program
{
    public static void Main()
    {
        string name;
        string inputText;
        int heightInCM;
        double weightKG;
        double heightInMeters;
        double bmi;

        Console.WriteLine("Enter your name:");
        name = Console.ReadLine();
        Console.WriteLine($"Hello {name}");
        Console.WriteLine("Enter height in centimeters");
        inputText = Console.ReadLine();
        heightInCM = Convert.ToInt32(inputText);
        heightInMeters = heightInCM / 100.0;
        Console.WriteLine($"Height in meters is {heightInMeters}m");


        Console.WriteLine("Enter your weight in kilograms");
        inputText = Console.ReadLine();
        weightKG = Convert.ToDouble(inputText);

        Console.WriteLine($"Your weight is {weightKG}kg");
        bmi = weightKG /( heightInMeters * heightInMeters);
        Console.WriteLine($"{name} your Body Mass Index is: {bmi}");
    }
}