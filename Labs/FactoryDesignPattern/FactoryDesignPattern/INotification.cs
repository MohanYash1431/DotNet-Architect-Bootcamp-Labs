using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern
{
    public interface INotification
    {
        void Send(string message);
    }
}
