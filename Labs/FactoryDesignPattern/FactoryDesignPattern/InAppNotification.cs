using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class InAppNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("In-App: " + message);
        }
    }
}
