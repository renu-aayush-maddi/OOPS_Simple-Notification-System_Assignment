using Notification_System.Interfaces;
using Notification_System.Models;

namespace Notification_System.Notifications
{
    internal class EmailNotification : INotification
    {
        User user;

        public EmailNotification(User user)
        {
            this.user = user;
        }
        public void SendNotification(string message)
        {
           
            Console.WriteLine("\n-----EMAIL NOTIFICATION-----");

            Console.WriteLine($"To : {user.Email}");

            Console.WriteLine($"Message : {message}");

            Console.WriteLine($"Sent Date : {DateTime.Now}");

            Console.WriteLine("------------------------------");
        }
    }
}