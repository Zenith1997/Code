using System;

public class TestRollback
{
    // Main method commented out to resolve entry point conflict for Task 5.3
    // This class is kept for reference but not used as an entry point
    /*
    public static void Main()
    {
        Console.WriteLine("Testing Transaction Rollback Functionality\n");
        
        // Test WithdrawTransaction rollback
        Account testAccount = new Account("Test Account", 1000);
        Console.WriteLine("Initial balance:");
        testAccount.Print();
        
        WithdrawTransaction withdraw = new WithdrawTransaction(testAccount, 300);
        withdraw.Execute();
        Console.WriteLine("After withdrawal:");
        withdraw.Print();
        
        withdraw.Rollback();
        Console.WriteLine("After rollback:");
        withdraw.Print();
        
        Console.WriteLine("Final balance:");
        testAccount.Print();
        
        // Test TransferTransaction rollback
        Account account1 = new Account("Account 1", 500);
        Account account2 = new Account("Account 2", 200);
        
        Console.WriteLine("\nTesting Transfer Rollback:");
        Console.WriteLine("Initial balances:");
        account1.Print();
        account2.Print();
        
        TransferTransaction transfer = new TransferTransaction(account1, account2, 100);
        transfer.Execute();
        Console.WriteLine("After transfer:");
        transfer.Print();
        
        transfer.Rollback();
        Console.WriteLine("After rollback:");
        transfer.Print();
        
        Console.WriteLine("Final balances:");
        account1.Print();
        account2.Print();
    }
    */
} 