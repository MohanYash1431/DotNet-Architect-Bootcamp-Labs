using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class EmailNotificationFactory : INotificationFactory
    {
        public INotification createNotification()
        {
            return new EmailNotification();
        }
    }
}
