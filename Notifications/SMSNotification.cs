using Notification_System.Interfaces;
using Notification_System.Models;

namespace Notification_System.Notifications
{
    internal class SMSNotification : INotification
    {
        User user;

        public SMSNotification(User user)
        {
            this.user = user;
        }
        public void SendNotification(string message)
        {
           
            Console.WriteLine("\n-----SMS NOTIFICATION-----");

            Console.WriteLine($"To : {user.PhoneNumber}");

            Console.WriteLine($"Message : {message}");

            Console.WriteLine($"Sent Date : {DateTime.Now}");

            Console.WriteLine("------------------------------");
        }
    }
}