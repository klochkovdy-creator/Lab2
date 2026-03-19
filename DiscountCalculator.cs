namespace SOLID_Fundamentals
{
    public interface IDiscountStrategy
    {
        decimal CalculateDiscount(decimal orderAmount);
    }

    public class RegularDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.05m;
    }

    public class PremiumDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.10m;
    }

    public class VipDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.15m;
    }

    public class StudentDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.08m;
    }

    public class SeniorDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => orderAmount * 0.07m;
    }

    public class NoDiscount : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal orderAmount) => 0;
    }

    public interface IShippingCostStrategy
    {
        decimal Calculate(decimal weight, string destination);
    }

    public class StandardShipping : IShippingCostStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 5.00m + (weight * 0.5m);
    }

    public class ExpressShipping : IShippingCostStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 15.00m + (weight * 1.0m);
    }

    public class OvernightShipping : IShippingCostStrategy
    {
        public decimal Calculate(decimal weight, string destination) => 25.00m + (weight * 2.0m);
    }

    public class InternationalShipping : IShippingCostStrategy
    {
        public decimal Calculate(decimal weight, string destination)
        {
            return destination switch
            {
                "USA" => 30.00m,
                "Europe" => 35.00m,
                "Asia" => 40.00m,
                _ => 50.00m
            };
        }
    }

    public class DiscountApplier
    {
        private readonly IDiscountStrategy _discountStrategy;

        public DiscountApplier(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public decimal ApplyDiscount(decimal amount) => _discountStrategy.CalculateDiscount(amount);
    }
}