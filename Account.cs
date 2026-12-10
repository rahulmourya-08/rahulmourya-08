using System.Dynamic;

public delegate void mydelegate(double amt, double balance);

namespace BankOfBarodaApp
{
    public abstract class Account
    {
        static int count =0;
        int Id;
        string _Name;
        double _Balance;
        public event mydelegate call;
        static Account()
        {
            Console.WriteLine("Bank Of Baroda");
        }
        public Account(string name,double balance)
        {
            if (count < 5)
            {
                Id= ++count;
                Name = name;
                Balance = balance;
            }
            else
            {
                throw new Exception("Account holders limit reached");
            }
        }
        public string Name
        {
            set{
                if(value.Length>2 || value.Length<=15)
                    _Name = value;
                else
                    throw new Exception("Name length should be 2<Name<15");
            }
            get{return _Name;}
        }
        public double Balance
        {
            protected set
            {
                _Balance = value;
            }
            get{return _Balance;}
        }

        public void SendMessage(double amt)
        {
            call(amt, Balance);
        }
        public abstract void Withdraw(double amt);
        public void Deposit(double amt)
        {
             Balance = Balance+amt;
        }
    }
}

