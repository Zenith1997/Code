using System;

public enum MenuOption
{
    NewAccount,
    FindAccount,
    Withdraw,
    Deposit,
    Transfer,
    Print,
    Quit
}

public class Program
{
    public static void Main()
    {
        MenuOption userSelection;
        
        // Create a new Bank object
        Bank bank = new Bank("My Bank");

        do
        {
            userSelection = ReadUserOption();
            switch (userSelection)
            {
                case MenuOption.NewAccount:
                    DoNewAccount(bank);
                    break;
                case MenuOption.FindAccount:
                    DoFindAccount(bank);
                    break;
                case MenuOption.Withdraw:
                    DoWithdraw(bank);
                    break;
                case MenuOption.Deposit:
                    DoDeposit(bank);
                    break;
                case MenuOption.Transfer:
                    DoTransfer(bank);
                    break;
                case MenuOption.Print:
                    DoPrint(bank);
                    break;
                case MenuOption.Quit:
                    Console.WriteLine("Goodbye!");
                    break;
            }
        }
        while (userSelection != MenuOption.Quit);
    }

    public static MenuOption ReadUserOption()
    {
        int option = -1;
        Console.WriteLine("*****************************");
        Console.WriteLine("*     BANKING SYSTEM MENU   *");
        Console.WriteLine("*****************************");

        Console.WriteLine("1 - NEW ACCOUNT");
        Console.WriteLine("2 - FIND ACCOUNT");
        Console.WriteLine("3 - WITHDRAW");
        Console.WriteLine("4 - DEPOSIT");
        Console.WriteLine("5 - TRANSFER");
        Console.WriteLine("6 - PRINT");
        Console.WriteLine("7 - QUIT");
        Console.WriteLine("-----------------------------");
        do
        {
            Console.Write("Enter your choice (1-7): ");
            try
            {
                option = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                option = -1;
            }
        }
        while (option > 7 || option < 1);
        return (MenuOption)(option - 1);
    }

    private static void DoNewAccount(Bank bank)
    {
        Console.Write("Enter account name: ");
        string name = Console.ReadLine();
        
        Console.Write("Enter starting balance: ");
        decimal startingBalance;
        try
        {
            startingBalance = Convert.ToDecimal(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("Invalid balance amount");
            return;
        }
        
        if (startingBalance >= 0)
        {
            Account newAccount = new Account(name, startingBalance);
            bank.AddAccount(newAccount);
            Console.WriteLine($"Account '{name}' created with starting balance: {startingBalance}");
        }
        else
        {
            Console.WriteLine("Starting balance cannot be negative");
        }
    }

    private static Account FindAccount(Bank fromBank)
    {
        Console.Write("Enter account name: ");
        String name = Console.ReadLine();
        Account result = fromBank.GetAccount(name);
        if (result == null)
        {
            Console.WriteLine($"No account found with name {name}");
        }
        return result;
    }

    private static void DoFindAccount(Bank bank)
    {
        Account account = FindAccount(bank);
        if (account != null)
        {
            Console.WriteLine($"Account found: {account.Name}");
            account.Print();
        }
    }

    private static void DoDeposit(Bank toBank)
    {
        Account toAccount = FindAccount(toBank);
        if (toAccount == null) return;
        
        // Read in the amount
        Console.WriteLine("Enter amount to deposit");
        decimal amount;
        try
        {
            amount = Convert.ToDecimal(Console.ReadLine());
        }
        catch
        {
            amount = -1;
        }
        
        if (amount > 0)
        {
            // Create the Deposit transaction
            DepositTransaction depositTransaction = new DepositTransaction(toAccount, amount);
            // Tell toBank to run the transaction
            toBank.ExecuteTransaction(depositTransaction);
            // Ask the transaction to Print
            depositTransaction.Print();
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }

    private static void DoWithdraw(Bank fromBank)
    {
        Account fromAccount = FindAccount(fromBank);
        if (fromAccount == null) return;
        
        Console.WriteLine("Enter amount to withdraw");
        decimal amount;
        try
        {
            amount = Convert.ToDecimal(Console.ReadLine());
        }
        catch
        {
            amount = -1;
        }
        
        if (amount > 0)
        {
            WithdrawTransaction withdrawTransaction = new WithdrawTransaction(fromAccount, amount);
            fromBank.ExecuteTransaction(withdrawTransaction);
            withdrawTransaction.Print();
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }

    private static void DoTransfer(Bank bank)
    {
        Console.WriteLine("Enter 'from' account name:");
        Account fromAccount = FindAccount(bank);
        if (fromAccount == null) return;
        
        Console.WriteLine("Enter 'to' account name:");
        Account toAccount = FindAccount(bank);
        if (toAccount == null) return;
        
        Console.WriteLine("Enter amount to transfer");
        decimal amount;
        try
        {
            amount = Convert.ToDecimal(Console.ReadLine());
        }
        catch
        {
            amount = -1;
        }
        
        if (amount > 0)
        {
            TransferTransaction transferTransaction = new TransferTransaction(fromAccount, toAccount, amount);
            bank.ExecuteTransaction(transferTransaction);
            transferTransaction.Print();
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }

    private static void DoPrint(Bank bank)
    {
        // For now, we'll need to implement a way to get all accounts
        // This is a simplified version - in a real application, you might want
        // to add a method to get all accounts from the bank
        Console.WriteLine("Print functionality - you can check individual accounts by name");
        Console.WriteLine("Use the FindAccount method to locate specific accounts");
    }
}