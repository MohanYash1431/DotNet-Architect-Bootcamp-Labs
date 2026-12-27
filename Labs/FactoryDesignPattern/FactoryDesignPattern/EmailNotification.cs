using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("Email: " + message);
        }
    }
}
