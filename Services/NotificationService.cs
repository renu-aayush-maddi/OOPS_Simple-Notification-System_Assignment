using Notification_System.Interfaces;

namespace Notification_System.Services
{
    internal class NotificationService
    {
        public void Send(INotification notification,string message)
        {
            notification.SendNotification(message);
        }

    }
}