using System.Security.Cryptography.X509Certificates;

namespace BankOfBarodaApp
{
    public class CurrentAccount : Account
    {
        public CurrentAccount(string name,double balance):base(name,balance){
        }
        public override void Withdraw(double amt)
        {
            if (Balance < 0)
            {
                throw new InsufficientBalanceException("Your Balance is currentlt in negetive");
            }
            Balance = Balance-amt;
            SendMessage(amt);
        }
    }
}