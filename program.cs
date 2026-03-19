using SOLID_Fundamentals;

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            IEmailSender emailSender = new EmailService();
            ISmsSender smsSender = new SmsService();

            var orderService = new OrderService(emailSender, smsSender);
            var notificationService = new NotificationService(emailSender);

            var testOrder = new Order
            {
                Id = 1,
                CustomerEmail = "customer@example.com",
                CustomerPhone = "+123456789",
                TotalAmount = 100,
                PaymentMethod = "Card",
                Items = new List<string> { "Item1" }
            };

            orderService.PlaceOrder(testOrder);
            notificationService.SendPromotion("customer@example.com", "50% off!");

            var paymentProcessor = new PaymentProcessor();
            var inventoryService = new InventoryService();
            var logger = new ConsoleLogger();
            var receiptGenerator = new ReceiptGenerator();
            var orderRepo = new OrderRepository();

            var orderProcessor = new OrderProcessor(orderRepo, paymentProcessor, inventoryService,
                                                     emailSender, logger, receiptGenerator);

            orderProcessor.AddOrder(testOrder);
            orderProcessor.ProcessOrder(1);

            IDiscountStrategy regularDiscount = new RegularDiscount();
            var discountApplier = new DiscountApplier(regularDiscount);
            decimal discount = discountApplier.ApplyDiscount(200);
            Console.WriteLine($"Regular discount: {discount}");

            Account savings = new SavingsAccount();
            savings.Deposit(500);
            Account checking = new CheckingAccount();
            checking.Deposit(200);

            var bank = new Bank();
            bank.Transfer(savings, checking, 50);
            bank.ProcessWithdrawal(savings, 400); 

            IOrderCrud customerPortal = new CustomerPortal();
            customerPortal.CreateOrder(testOrder);

            IOrderCrud orderManager = new OrderManager();
            orderManager.CreateOrder(testOrder);

            ((IOrderPayment)orderManager).ProcessPayment(testOrder);
        }
    }
}