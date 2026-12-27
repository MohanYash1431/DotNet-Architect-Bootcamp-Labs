using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class SmsNotificationFactory : INotificationFactory
    {
        public INotification createNotification()
        {
            return new SmsNotification();
        }
    }
}
