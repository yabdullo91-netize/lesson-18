using System;

namespace lesson_18;

public class Account1
{
    public string Name { get;set; }
    public double Balance { get;set; }

    public Account1(string name, double balance)
    {
        Name = name;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
        }
    }
    public override string ToString()
    {
        return $"{Name} balance: {(int)Balance}";
    }
}
