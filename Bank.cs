namespace SOLID_Fundamentals
{
    public abstract class Account
    {
        public decimal Balance { get; protected set; }

        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public abstract bool TryWithdraw(decimal amount);

        public virtual decimal CalculateInterest()
        {
            return Balance * 0.01m;
        }
    }

    public class SavingsAccount : Account
    {
        public decimal MinimumBalance { get; } = 100m;

        public override bool TryWithdraw(decimal amount)
        {
            if (Balance - amount < MinimumBalance)
                return false;
            Balance -= amount;
            return true;
        }
    }

    public class CheckingAccount : Account
    {
        public decimal OverdraftLimit { get; } = 500m;

        public override bool TryWithdraw(decimal amount)
        {
            if (Balance - amount < -OverdraftLimit)
                return false;
            Balance -= amount;
            return true;
        }
    }

    public class FixedDepositAccount : Account
    {
        public DateTime MaturityDate { get; }

        public FixedDepositAccount(DateTime maturityDate)
        {
            MaturityDate = maturityDate;
        }

        public override bool TryWithdraw(decimal amount)
        {
            if (DateTime.Now < MaturityDate)
                return false;
            if (amount > Balance)
                return false;
            Balance -= amount;
            return true;
        }

        public override decimal CalculateInterest()
        {
            return Balance * 0.05m;
        }
    }

    public class Bank
    {
        public void ProcessWithdrawal(Account account, decimal amount)
        {
            if (account.TryWithdraw(amount))
                Console.WriteLine($"Successfully withdrew {amount}");
            else
                Console.WriteLine($"Withdrawal failed: conditions not met");
        }

        public void Transfer(Account from, Account to, decimal amount)
        {
            if (from.TryWithdraw(amount))
            {
                to.Deposit(amount);
                Console.WriteLine($"Transfer of {amount} completed");
            }
            else
            {
                Console.WriteLine($"Transfer failed: cannot withdraw from source account");
            }
        }
    }
}