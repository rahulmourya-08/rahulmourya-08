using System;
using BankOfBarodaApp;

public class Handler
{
    public static void sendSMS(double amt, double balance)
    {
        Console.WriteLine("SMS: {0} Amount has been deducted from your account, Remaining Balance: {1}", amt, balance);
    }
    public static void sendEmail(double amt, double balance)
    {
        Console.WriteLine("Email: {0} Amount has been deducted from your account, Remaining Balance: {1}", amt, balance);
    }
}

public class Program2
{
    public static void Main(string[] args)
    {
        List<Account> acc = new List<Account>();
        acc.Add(new SavingAccount("Pranav", 100000));
        acc.Add(new CurrentAccount("Aditya", 70000));
        acc.Add(new SavingAccount("Siddhesh", 800000));

        foreach(Account a in acc)
        {
            a.call += Handler.sendSMS;
            a.call += Handler.sendEmail;
        }
        acc[1].Deposit(1000);
        acc[1].Withdraw(2000);

    }
}