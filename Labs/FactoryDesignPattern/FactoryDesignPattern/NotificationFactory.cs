using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public static class NotificationFactory
    {
        public static INotification CreateNotification(string type)
        {
            switch (type.ToLower())
            {
                case "email":
                    return new EmailNotification();
                case "sms":
                    return new SmsNotification();
                case "push":
                    return new PushNotification();
                case "whatsapp":
                    return new WhatsAppNotification();
                case "inapp":
                    return new InAppNotification();
                default:
                    return null;
            }
        }
    }
}
