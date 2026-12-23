using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Threading vs Async-Await Simulation ===");

        ThreadingSimulation();

        AsyncSimulation().GetAwaiter().GetResult();
    }

    static void ThreadingSimulation()
    {
        Console.WriteLine("\n--- Threading Simulation ---");

        Stopwatch stopwatch = Stopwatch.StartNew();

        Thread[] threads = new Thread[5];

        for (int i = 0; i < 5; i++)
        {
            int taskNumber = i + 1;

            threads[i] = new Thread(() =>
            {
                Console.WriteLine(
                    $"Task {taskNumber} started on Thread {Thread.CurrentThread.ManagedThreadId}"
                );

                Thread.Sleep(2000);

                Console.WriteLine(
                    $"Task {taskNumber} completed on Thread {Thread.CurrentThread.ManagedThreadId}"
                );
            });

            threads[i].Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        stopwatch.Stop();

        Console.WriteLine(
            $"Threading total execution time: {stopwatch.ElapsedMilliseconds} ms"
        );
    }

    static async Task AsyncSimulation()
    {
        Console.WriteLine("\n--- Async/Await Simulation ---");

        Stopwatch stopwatch = Stopwatch.StartNew();

        Task[] tasks = new Task[5];

        for (int i = 0; i < 5; i++)
        {
            int taskNumber = i + 1;
            tasks[i] = SimulateAsyncTask(taskNumber);
        }

        await Task.WhenAll(tasks);

        stopwatch.Stop();

        Console.WriteLine(
            $"Async/Await total execution time: {stopwatch.ElapsedMilliseconds} ms"
        );
    }

    static async Task SimulateAsyncTask(int taskNumber)
    {
        Console.WriteLine(
            $"Task {taskNumber} started on Thread {Thread.CurrentThread.ManagedThreadId}"
        );

        await Task.Delay(2000);

        Console.WriteLine(
            $"Task {taskNumber} completed on Thread {Thread.CurrentThread.ManagedThreadId}"
        );
    }

}
