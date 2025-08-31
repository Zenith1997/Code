using System;


public class Account
{
    private decimal _balance;
    private string _name;

    public Account(string name, decimal startingBalance)
    {
        _name = name;
        _balance = startingBalance;
    }

    public bool Deposit(decimal amountToAdd)
    {
        try
        {
               if (amountToAdd > 0)
        {
            _balance += amountToAdd;
            return true;
        }
        return false;
        }
        catch
        {   
            System.Console.WriteLine("Error");
            return false;
        }
     
    }
    public bool Withdraw(decimal amountToWithDraw)
    {
        try
        {
            if (amountToWithDraw < 0)
            {
                System.Console.WriteLine("Invalid amount to withdraw");
                return false;
            }
            else if (_balance - amountToWithDraw < 0)
            {
                System.Console.WriteLine("Insufficient funds");
                return false;
            }
            _balance -= amountToWithDraw;
            return true;
        }
        catch
        {
            System.Console.WriteLine("Error");
            return false;
        }
      
    }


    public string Name
    {
        get { return _name; }
    }
    public void Print()
    {
        Console.WriteLine($"{Name} balance is {_balance}");
        System.Console.WriteLine("                        ");
    }

}