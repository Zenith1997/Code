using System;
using System.Collections.Generic;

public class Bank
{
    private List<Account> _accounts;
    private string _name;

    public Bank(string name)
    {
        _name = name;
        _accounts = new List<Account>();
    }

    public string Name
    {
        get { return _name; }
    }

    public void AddAccount(Account account)
    {
        _accounts.Add(account);
    }

    public Account GetAccount(string name)
    {
        foreach (Account account in _accounts)
        {
            if (account.Name == name)
            {
                return account;
            }
        }
        return null; // No account found with matching name
    }

    public void ExecuteTransaction(DepositTransaction transaction)
    {
        transaction.Execute();
    }

    public void ExecuteTransaction(WithdrawTransaction transaction)
    {
        transaction.Execute();
    }

    public void ExecuteTransaction(TransferTransaction transaction)
    {
        transaction.Execute();
    }
}


