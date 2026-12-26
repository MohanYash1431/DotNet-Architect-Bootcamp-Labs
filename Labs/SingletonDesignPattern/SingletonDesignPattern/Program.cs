////Inspection Service
//using SingletonDesignPattern;

//Logger logger1 = Logger.GetInstance();
//logger1.AppendLog("Inspection Created");

////Compaign Service
//Logger logger2 = Logger.GetInstance();
//logger2.AppendLog("Compaign started");

////Notification Service
//Logger logger3 = Logger.GetInstance();
//logger3.AppendLog("Notification Sent");


////Print log

//logger1.DisplayLogs();

using SingletonDesignPattern;

// COMMENTED OUT CODE BELOW IS FOR MULTI THREADING TESTING
ThreadStart task = () =>
{
    Logger.GetInstance();
};

Thread thread1 = new Thread(task);
Thread thread2 = new Thread(task);

thread1.Start();
thread2.Start();

thread1.Join();
thread2.Join();