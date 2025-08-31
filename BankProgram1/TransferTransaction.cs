using System;

public class TransferTransaction
{
    private Account _fromAccount;
    private Account _toAccount;
    private decimal _amount;
    private WithdrawTransaction _withdrawTransaction;
    private DepositTransaction _depositTransaction;
    private bool _executed = false;
    private bool _reversed = false;

    public bool Success
    {
        get
        {
            return _withdrawTransaction.Success && _depositTransaction.Success;
        }
    }

    public bool Executed
    {
        get
        {
            return _executed;
        }
    }

    public bool Reversed
    {
        get
        {
            return _reversed;
        }
    }

    public TransferTransaction(Account fromAccount, Account toAccount, decimal amount)
    {
        _fromAccount = fromAccount;
        _toAccount = toAccount;
        _amount = amount;
        _withdrawTransaction = new WithdrawTransaction(_fromAccount, _amount);
        _depositTransaction = new DepositTransaction(_toAccount, _amount);
    }

    public void Execute()
    {
        if (_executed)
        {
            throw new Exception("Cannot execute this transaction as it has already been executed");
        }

        _executed = true;
        _withdrawTransaction.Execute();

        if (_withdrawTransaction.Success)
        {
            _depositTransaction.Execute();
            if (!_depositTransaction.Success)
            {
                _withdrawTransaction.Rollback();
            }
        }
    }

    public void Rollback()
    {
        if (!_executed)
        {
            throw new Exception("Cannot rollback this transaction as it has not been executed");
        }
        if (_reversed)
        {
            throw new Exception("Cannot rollback this transaction as it has already been reversed");
        }

        if (_withdrawTransaction.Success)
        {
            _withdrawTransaction.Rollback();
        }
        if (_depositTransaction.Success)
        {
            _depositTransaction.Rollback();
        }

        _reversed = true;
    }

    public void Print()
    {
        Console.WriteLine($"Transferred ${_amount} from {_fromAccount.Name} to {_toAccount.Name}");
        Console.WriteLine("  Withdraw Transaction:");
        _withdrawTransaction.Print();
        Console.WriteLine("  Deposit Transaction:");
        _depositTransaction.Print();
    }
} 