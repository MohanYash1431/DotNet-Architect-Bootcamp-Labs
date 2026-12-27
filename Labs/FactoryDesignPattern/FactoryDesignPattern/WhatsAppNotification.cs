using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class WhatsAppNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("WhatsApp: " + message);
        }   
    }
}
