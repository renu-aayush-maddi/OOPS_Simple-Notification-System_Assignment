using Notification_System.Models;
using Notification_System.Notifications;
using Notification_System.Services;

namespace Notification_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<User> users = new List<User>();

            NotificationService service = new NotificationService();

            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== NOTIFICATION MENU ===");

                Console.WriteLine("1.Add User");
                Console.WriteLine("2.View All Users");
                Console.WriteLine("3.Send Email To All Users");
                Console.WriteLine("4.Send SMS To All Users");
                Console.WriteLine("5.Exit");
                Console.WriteLine("Enter Choice");

                int choice;

                while (!int.TryParse(Console.ReadLine(),out choice))
                {
                    Console.WriteLine("Invalid Input");
                }

                switch (choice)
                {
                    case 1:
                        User user = new User();
                        Console.WriteLine("Enter User Name");
                        user.Name = Console.ReadLine();

                        Console.WriteLine("Enter Email");
                        user.Email = Console.ReadLine();

                        Console.WriteLine("Enter Phone Number");
                        user.PhoneNumber = Console.ReadLine();

                        users.Add(user);

                        Console.WriteLine("User Added Successfully");

                        break;

                    case 2:
                        if (users.Count == 0)
                        {
                            Console.WriteLine("No Users Available");
                            break;
                        }

                        Console.WriteLine("\n=== USERS LIST ===");

                        foreach (var item in users)
                        {
                            Console.WriteLine(item);
                            System.Console.WriteLine("-------------");
                        }
                        break;

                    case 3:
                        if (users.Count == 0)
                        {
                            Console.WriteLine("No Users Available");
                            break;
                        }

                        Console.WriteLine("Enter Email Message");

                        string emailMessage =
                            Console.ReadLine();

                        foreach (var item in users)
                        {
                            EmailNotification email = new EmailNotification(item);
                            service.Send(email,emailMessage);
                        }
                        break;

                    case 4:
                        if (users.Count == 0)
                        {
                            Console.WriteLine("No Users Available");
                            break;
                        }

                        Console.WriteLine("Enter SMS Message");
                        string smsMessage =
                            Console.ReadLine();

                        foreach (var item in users)
                        {
                            SMSNotification sms = new SMSNotification(item);
                            service.Send(sms, smsMessage);
                        }
                        break;

                    case 5:
                        running = false;
                        Console.WriteLine("Application Closed");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }
            }
        }
    }
}