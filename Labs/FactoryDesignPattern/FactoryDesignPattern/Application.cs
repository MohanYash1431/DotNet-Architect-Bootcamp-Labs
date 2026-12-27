using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class Application
    {
        public void SendNotification(INotificationFactory factory, string message)
        {
           INotification notification = factory.createNotification();
            if (notification != null)
            {
                notification.Send(message);
            }
            else
            {
                Console.WriteLine("Invalid notification type.");
            }
        }
    }
}
