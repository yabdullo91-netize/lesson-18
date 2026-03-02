using System;

namespace lesson_18;

public class Debt
{
    public double balance{get;set;}
    public double interestRate{get;set;}
    public Debt(double balance, double interestRate)
    {
        this.balance = balance;
        this.interestRate = interestRate;
    }
    public double initialBalance {get;set;}
    public double initialInterestRate {get;set;}
    public void PrintBalance()
    {
        System.Console.WriteLine($"{balance}");
    }
    public double WaitOneYear()
    {
        balance = balance * (1 + interestRate);
        return balance;
    }
}
