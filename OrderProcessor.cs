namespace SOLID_Fundamentals
{
    public interface IPaymentProcessor
    {
        void ProcessPayment(string paymentMethod, decimal amount);
    }

    public interface IInventoryService
    {
        void UpdateInventory(List<string> items);
    }

    public interface ILogger
    {
        void Log(string message);
    }

    public interface IReceiptGenerator
    {
        void GenerateReceipt(Order order);
    }

    public interface IOrderRepository
    {
        void Add(Order order);
        Order GetById(int id);
        IEnumerable<Order> GetAll();
    }

    public interface IReportGenerator
    {
        void GenerateMonthlyReport(IEnumerable<Order> orders);
    }

    public interface IExcelExporter
    {
        void ExportToExcel(string filePath, IEnumerable<Order> orders);
    }

    public class PaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(string paymentMethod, decimal amount) { }
    }

    public class InventoryService : IInventoryService
    {
        public void UpdateInventory(List<string> items) { }
    }

    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"LOG: {message}");
        }
    }

    public class ReceiptGenerator : IReceiptGenerator
    {
        public void GenerateReceipt(Order order) { }
    }

    public class OrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new List<Order>();

        public void Add(Order order)
        {
            _orders.Add(order);
            Console.WriteLine($"Order {order.Id} added");
        }

        public Order GetById(int id) => _orders.FirstOrDefault(o => o.Id == id);
        public IEnumerable<Order> GetAll() => _orders;
    }

    public class ReportGenerator : IReportGenerator
    {
        public void GenerateMonthlyReport(IEnumerable<Order> orders)
        {
            decimal totalRevenue = orders.Sum(o => o.TotalAmount);
            int totalOrders = orders.Count();
            Console.WriteLine($"Monthly Report: {totalOrders} orders, Revenue: {totalRevenue:C}");
        }
    }

    public class ExcelExporter : IExcelExporter
    {
        public void ExportToExcel(string filePath, IEnumerable<Order> orders)
        {
            Console.WriteLine($"Exporting orders to {filePath}");
        }
    }

    public class OrderProcessor
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentProcessor _paymentProcessor;
        private readonly IInventoryService _inventoryService;
        private readonly IEmailSender _emailSender;
        private readonly ILogger _logger;
        private readonly IReceiptGenerator _receiptGenerator;

        public OrderProcessor(
            IOrderRepository orderRepository,
            IPaymentProcessor paymentProcessor,
            IInventoryService inventoryService,
            IEmailSender emailSender,
            ILogger logger,
            IReceiptGenerator receiptGenerator)
        {
            _orderRepository = orderRepository;
            _paymentProcessor = paymentProcessor;
            _inventoryService = inventoryService;
            _emailSender = emailSender;
            _logger = logger;
            _receiptGenerator = receiptGenerator;
        }

        public void AddOrder(Order order)
        {
            _orderRepository.Add(order);
        }

        public void ProcessOrder(int orderId)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null) return;

            Console.WriteLine($"Processing order {orderId}");

            if (order.TotalAmount <= 0)
                throw new Exception("Invalid order amount");

            _paymentProcessor.ProcessPayment(order.PaymentMethod, order.TotalAmount);
            _inventoryService.UpdateInventory(order.Items);
            _emailSender.SendEmail(order.CustomerEmail, $"Order {orderId} processed", "Your order has been processed");
            _logger.Log($"Order {orderId} processed at {DateTime.Now}");
            _receiptGenerator.GenerateReceipt(order);
        }
    }
}