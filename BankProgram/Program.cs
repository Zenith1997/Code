public enum MenuOption
{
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


        Account jakesAccount = new Account("Jake's Account", 1000);
        Account myAccount = new Account("My Account", 500);


        do
        {
            userSelection = ReadUserOption();
            switch (userSelection)
            {
                case MenuOption.Withdraw:
                    DoWithdraw(jakesAccount);
                    break;
                case MenuOption.Deposit:
                    DoDeposit(jakesAccount);
                    break;
                case MenuOption.Transfer:
                    DoTransfer(jakesAccount, myAccount);
                    break;
                case MenuOption.Print:
                    DoPrint(jakesAccount);
                    DoPrint(myAccount);
                    break;
                case MenuOption.Quit:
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

        Console.WriteLine("1 - WITHDRAW");
        Console.WriteLine("2 - DEPOSIT");
        Console.WriteLine("3 - TRANSFER");
        Console.WriteLine("4 - PRINT");
        Console.WriteLine("5 - QUIT");
        Console.WriteLine("-----------------------------");
        do
        {
            Console.Write("Enter your choice (1-4): ");
            try
            {

                option = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                option = -1;
            }
        }
        while (option > 5 || option < 1);
        return (MenuOption)(option - 1);
    }


    private static void DoDeposit(Account account)
    {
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
            DepositTransaction depositTransaction = new DepositTransaction(account, amount);
            depositTransaction.Execute();
            depositTransaction.Print();
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }
    private static void DoWithdraw(Account account)
    {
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
            WithdrawTransaction withdrawTransaction = new WithdrawTransaction(account, amount);
            withdrawTransaction.Execute();
            withdrawTransaction.Print();
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }
    private static void DoTransfer(Account fromAccount, Account toAccount)
    {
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
            transferTransaction.Execute();
            transferTransaction.Print();
        }
        else
        {
            Console.WriteLine("Invalid amount");
        }
    }

    private static void DoPrint(Account account)
    {
        account.Print();
    }
}