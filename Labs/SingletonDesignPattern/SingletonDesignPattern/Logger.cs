using System;
using System.Collections.Generic;
using System.Text;

namespace SingletonDesignPattern
{
    public class Logger
    {
        //Variable to Hold the shared instance
        private static Logger? instance = null;

        //lock object to synchronize threads during first access to the shared instance
        private static readonly object lockObj = new object();
        private List<string> logs;

        private Logger()
        {
            Console.WriteLine("Logger object created");

            logs = new List<string>();
        }

        //Provide access to the shared instance
        public static Logger GetInstance()
        {
            if (instance == null)
            {
                lock (lockObj)
                {
                    if (instance == null)
                    {
                        instance = new Logger();
                    }
                }
            }

            return instance;
        }

        public void AppendLog(string log)
        {
            logs.Add(log);
        }

        public void DisplayLogs()
        {
            foreach(var log in logs)
            {
                Console.WriteLine(log);
            }
        }

    }
}
