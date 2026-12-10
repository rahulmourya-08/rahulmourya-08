using System.Security.Cryptography.X509Certificates;

namespace BankOfBarodaApp
{
    public class SavingAccount : Account
    {
        public SavingAccount(string name,double balance):base(name,balance){
        }
        public static double PayIntrest(Account a)
        {
             return a.Balance*0.05;
        }
        public void AddIntrest(double intrest)
        {
            Balance += intrest;
        }
        public override void Withdraw(double amt)
        {
            if(Balance-amt >= 1000)
            {
                Balance = Balance-amt;
                SendMessage(amt);
            }
            else
            {
                throw new InsufficientBalanceException($"Insufficient balance to withdraw : {amt}");
            }
        }
    }
}