using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class WhatsAppNotificationFactory : INotificationFactory
    {
        public INotification createNotification()
        {
            return new WhatsAppNotification();
        }
    }
}
