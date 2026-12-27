using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class PushNotificationFactory : INotificationFactory
    {
        public INotification createNotification()
        {
            return new PushNotification();
        }
    }
}
