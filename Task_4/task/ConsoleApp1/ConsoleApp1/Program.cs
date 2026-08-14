namespace ConsoleApp1
{
    using System;

    public class Account
    {
        public string Name { get; set; }
        public double Balance { get; set; }

        public Account(string name = "Unnamed Account", double balance = 0.0)
        {
            this.Name = name;
            this.Balance = balance;
        }

        public virtual bool Deposit(double amount)
        {
            if (amount < 0)
                return false;
            else
            {
                Balance += amount;
                return true;
            }
        }

        public virtual bool Withdraw(double amount)
        {
            if (Balance - amount >= 0)
            {
                Balance -= amount;
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    class SavingsAccount : Account
    {
        public SavingsAccount(string name = "Unnamed Account", double balance = 0.0, double rate = 0.0) : base(name , balance)
        {
           this.Rate = rate;
        }

        public double Rate { get; set; }
       
    }

    class CheckingAccount : Account
    {
        private  double Fee = 1.50;
        public CheckingAccount(string name = "Unnamed Account", double balance = 0.0, double fee = 0.0) : base(name, balance)
        {
            

        }

       

        public override bool Withdraw(double amount)
        {
            double total = amount + Fee;
            if (Balance - total >= 0)
            {
                Balance -= total;
                return true;
            }
            else
            {
                return false;
            }
        }



    }

    class TrustAccount : SavingsAccount
    {
        private int withdrawalCount = 0;
        private const int MaxWithdrawalsPerYear = 3;
        private const double BonusThreshold = 5000.0;
        private const double BonusAmount = 50.0;
        public TrustAccount(string name = "Unnamed Account", double balance = 0.0, double rate = 0.0) : base(name, balance ,rate)
        {
           
        }
        public override bool Deposit(double amount)
        {
            bool success = base.Deposit(amount); 

            if (success && amount >= BonusThreshold)
            {
                Balance += BonusAmount;
            }

            return success;
        }

        public override bool Withdraw(double amount)
        {
            if (withdrawalCount >= MaxWithdrawalsPerYear)
                return false;

            if (amount >= 0.2 * Balance)
                return false;

            bool success = base.Withdraw(amount);

            if (success)
                withdrawalCount++;

            return success;
        }

    }


    internal class Program
    {
        static void Main(string[] args)
        {
            // Accounts
            var accounts = new List<Account>();
            accounts.Add(new Account());
            accounts.Add(new Account("Larry"));
            accounts.Add(new Account("Moe", 2000));
            accounts.Add(new Account("Curly", 5000));

            AccountUtil.Deposit(accounts, 1000);
            AccountUtil.Withdraw(accounts, 2000);

            // Savings
            var savAccounts = new List<SavingsAccount>();
            savAccounts.Add(new SavingsAccount());
            savAccounts.Add(new SavingsAccount("Superman"));
            savAccounts.Add(new SavingsAccount("Batman", 2000));
            savAccounts.Add(new SavingsAccount("Wonderwoman", 5000, 5.0));

            AccountUtil.Deposit(savAccounts, 1000);
            AccountUtil.Withdraw(savAccounts, 2000);

            // Checking
            var checAccounts = new List<CheckingAccount>();
            checAccounts.Add(new CheckingAccount());
            checAccounts.Add(new CheckingAccount("Larry2"));
            checAccounts.Add(new CheckingAccount("Moe2", 2000));
            checAccounts.Add(new CheckingAccount("Curly2", 5000));

            AccountUtil.Deposit(checAccounts, 1000);
            AccountUtil.Withdraw(checAccounts, 2000);
            AccountUtil.Withdraw(checAccounts, 2000);

            // Trust
            var trustAccounts = new List<TrustAccount>();
            trustAccounts.Add(new TrustAccount());
            trustAccounts.Add(new TrustAccount("Superman2"));
            trustAccounts.Add(new TrustAccount("Batman2", 2000));
            trustAccounts.Add(new TrustAccount("Wonderwoman2", 5000, 5.0));

            AccountUtil.Deposit(trustAccounts, 1000);
            AccountUtil.Deposit(trustAccounts, 6000);
            AccountUtil.Withdraw(trustAccounts, 2000);
            AccountUtil.Withdraw(trustAccounts, 3000);
            AccountUtil.Withdraw(trustAccounts, 500);

            Console.WriteLine();

        }
    }

    public static class AccountUtil
    {
        public static void Deposit<T>(List<T> accounts, double amount) where T : Account
        {
            Console.WriteLine("\n=== Depositing to Accounts =================================");
            foreach (var acc in accounts)
            {
                if (acc.Deposit(amount))
                    Console.WriteLine($"Deposited {amount} to {acc.Name}");
                else
                    Console.WriteLine($"Failed Deposit of {amount} to {acc.Name}");
            }
        }

        public static void Withdraw<T>(List<T> accounts, double amount) where T : Account
        {
            Console.WriteLine("\n=== Withdrawing from Accounts ==============================");
            foreach (var acc in accounts)
            {
                if (acc.Withdraw(amount))
                    Console.WriteLine($"Withdrew {amount} from {acc.Name}");
                else
                    Console.WriteLine($"Failed Withdrawal of {amount} from {acc.Name}");
            }
        }
    }



}
