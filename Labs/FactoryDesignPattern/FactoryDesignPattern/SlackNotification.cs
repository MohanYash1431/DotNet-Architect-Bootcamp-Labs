using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public class SlackNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("Sending Slack notification: " + message);
        }
    }
}
