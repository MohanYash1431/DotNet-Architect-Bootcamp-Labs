using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class PushNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("Push: " + message);
        }
    }
}
