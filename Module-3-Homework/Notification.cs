using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface INotificationSender
{
    void Send(string message);
}

public class EmailSender : INotificationSender
{
    public void Send(string message)
    {
        Console.WriteLine("Email sent: " + message);
    }
}

public class SmsSender : INotificationSender
{
    public void Send(string message)
    {
        Console.WriteLine("SMS sent: " + message);
    }
}

public class NotificationService
{
    private readonly INotificationSender _sender;

    public NotificationService(INotificationSender sender)
    {
        _sender = sender;
    }

    public void SendNotification(string message)
    {
        _sender.Send(message);
    }
}





























//        public void SendEmail(string message)
//        {
//            Console.WriteLine("Email sent: " + message);
//        }
//    }

//    public class SmsSender
//    {
//        public void SendSms(string message)
//        {
//            Console.WriteLine("SMS sent: " + message);
//        }
//    }

//    public class NotificationService
//    {
//        private EmailSender emailSender = new EmailSender();
//        private SmsSender smsSender = new SmsSender();

//        public void SendNotification(string message)
//        {
//            emailSender.SendEmail(message);
//            smsSender.SendSms(message);
//        }
//    }

//}
