namespace BankApp.Domain.Entities;

public class Account
{
    public decimal Balance { get; private set; }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new Exception("Amount must be positive.");
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new Exception("Invalid amount.");
        if (amount > Balance)
            throw new Exception("Insufficient funds.");
        Balance -= amount;
    }
}