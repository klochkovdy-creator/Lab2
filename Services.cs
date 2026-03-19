namespace SOLID_Fundamentals
{
    public interface IEmailSender
    {
        void SendEmail(string to, string subject, string body);
    }

    public interface ISmsSender
    {
        void SendSms(string phoneNumber, string message);
    }

    public class EmailService : IEmailSender
    {
        public void SendEmail(string to, string subject, string body)
        {
            Console.WriteLine($"Sending email to {to}: {subject}");
        }
    }

    public class SmsService : ISmsSender
    {
        public void SendSms(string phoneNumber, string message)
        {
            Console.WriteLine($"Sending SMS to {phoneNumber}: {message}");
        }
    }

    public class OrderService
    {
        private readonly IEmailSender _emailSender;
        private readonly ISmsSender _smsSender;

        public OrderService(IEmailSender emailSender, ISmsSender smsSender)
        {
            _emailSender = emailSender;
            _smsSender = smsSender;
        }

        public void PlaceOrder(Order order)
        {
            _emailSender.SendEmail(order.CustomerEmail, "Order Confirmation", "Your order has been placed");
            _smsSender.SendSms(order.CustomerPhone, "Your order has been placed");
        }
    }

    public class NotificationService
    {
        private readonly IEmailSender _emailSender;

        public NotificationService(IEmailSender emailSender)
        {
            _emailSender = emailSender;
        }

        public void SendPromotion(string email, string promotion)
        {
            _emailSender.SendEmail(email, "Special Promotion", promotion);
        }
    }
}