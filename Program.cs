using System;

class BankAccount
{
    public string Owner { get; }
    public decimal Balance { get; private set; }

    public BankAccount(string owner, decimal initialBalance)
    {
        Owner = owner;
        Balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
            Balance -= amount;
    }
}

class Program
{
    static void Main()
    {
        var account = new BankAccount("User", 1000);
        account.Deposit(200);
        account.Withdraw(150);
        Console.WriteLine($"Final Balance: {account.Balance}");
    }
}
