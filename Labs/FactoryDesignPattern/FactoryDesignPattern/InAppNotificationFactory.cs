using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class InAppNotificationFactory : INotificationFactory
    {
        public INotification createNotification()
        {
            return new InAppNotification();
        }
    }
}
