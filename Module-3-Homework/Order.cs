using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_3_Homework
{
    //public class Order
    //{
    //    public string ProductName { get; set; }
    //    public int Quantity { get; set; }
    //    public double Price { get; set; }

    //    public double CalculateTotalPrice()
    //    {
    //        // Рассчет стоимости с учетом скидок
    //        return Quantity * Price * 0.9;
    //    }

    //    public void ProcessPayment(string paymentDetails)
    //    {
    //        // Логика обработки платежа
    //        Console.WriteLine("Payment processed using: " + paymentDetails);
    //    }

    //    public void SendConfirmationEmail(string email)
    //    {
    //        // Логика отправки уведомления
    //        Console.WriteLine("Confirmation email sent to: " + email);
    //    }
    //}

    public class Order
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public double Price { get; set; }
    }

    public class CalculatePrice
    {
        public double CalculateTotalPrice(int Quantity , double Price)
        {
            // Рассчет стоимости с учетом скидок
            return Quantity * Price * 0.9;
        }
    }

    public class Payment
    {
        public void ProcessPayment(string paymentDetails)
        {
            // Логика обработки платежа
            Console.WriteLine("Payment processed using: " + paymentDetails);
        }
    }

    public class SendEmail
    {
        public void SendConfirmationEmail(string email)
        {
            // Логика отправки уведомления
            Console.WriteLine("Confirmation email sent to: " + email);
        }
    }

}



