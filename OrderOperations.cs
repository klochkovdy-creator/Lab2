namespace SOLID_Fundamentals
{
    public interface IOrderCrud
    {
        void CreateOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(int orderId);
    }

    public interface IOrderPayment
    {
        void ProcessPayment(Order order);
    }

    public interface IOrderShipping
    {
        void ShipOrder(Order order);
    }

    public interface IOrderInvoice
    {
        void GenerateInvoice(Order order);
    }

    public interface INotificationSender
    {
        void SendNotification(Order order);
    }

    public interface IExcelExport
    {
        void ExportToExcel(string filePath);
    }

    public interface IDatabaseBackup
    {
        void BackupDatabase();
        void RestoreDatabase();
    }

    public class OrderManager : IOrderCrud, IOrderPayment, IOrderShipping, IOrderInvoice,
                                INotificationSender, IExcelExport, IDatabaseBackup
    {
        public void CreateOrder(Order order) => Console.WriteLine("Order created");
        public void UpdateOrder(Order order) => Console.WriteLine("Order updated");
        public void DeleteOrder(int orderId) => Console.WriteLine("Order deleted");
        public void ProcessPayment(Order order) => Console.WriteLine("Payment processed");
        public void ShipOrder(Order order) => Console.WriteLine("Order shipped");
        public void GenerateInvoice(Order order) => Console.WriteLine("Invoice generated");
        public void SendNotification(Order order) => Console.WriteLine("Notification sent");
        public void ExportToExcel(string filePath) => Console.WriteLine("Exported to Excel");
        public void BackupDatabase() => Console.WriteLine("Database backed up");
        public void RestoreDatabase() => Console.WriteLine("Database restored");
    }

    public class CustomerPortal : IOrderCrud
    {
        public void CreateOrder(Order order) => Console.WriteLine("Order created by customer");
        public void UpdateOrder(Order order) => Console.WriteLine("Order updated by customer");
        public void DeleteOrder(int orderId) => Console.WriteLine("Order deleted by customer");
    }
}