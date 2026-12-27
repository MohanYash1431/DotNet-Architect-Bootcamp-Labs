using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS: " + message);
        }
    }
}
