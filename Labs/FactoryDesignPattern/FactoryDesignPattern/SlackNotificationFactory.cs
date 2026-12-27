using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class SlackNotificationFactory : INotificationFactory
    {
        public INotification createNotification()
        {
            return new SlackNotification();
        }
    }
}
