using System;
using System.Collections.Generic;
using System.Threading;

namespace LoadBalancerWithRateLimitter
{
    public class Server
    {
        public int Id { get; }
        public Server(int id)
        {
            Id = id;
        }

        public void HandleRequest(string clientId)
        {
            Console.WriteLine($"Server {Id} is handling request: {clientId}");
        }
    }
    public class LoadBalancer(List<Server> servers)
    {
       private readonly List<Server> _servers = servers;
       private int _currentIndex = 0;

        public void DistributeRequest(string clientId)
        {
            var server = _servers[_currentIndex];
            server.HandleRequest(clientId);
            _currentIndex = (_currentIndex + 1) % _servers.Count;
        }
    }
    public class RateLimiter
    {
        private readonly int _maxRequests;
        private readonly TimeSpan _timeWindow;

        private readonly Dictionary<string, Queue<DateTime>> _clientLogs = new Dictionary<string, Queue<DateTime>>();

        public RateLimiter(int maxRequests, TimeSpan timeWindow)
        {
            _maxRequests = maxRequests;
            _timeWindow = timeWindow;
        }

        public bool IsRequestAllowed(string clientId)
        {
            if (!_clientLogs.ContainsKey(clientId))
            {
                _clientLogs[clientId] = new Queue<DateTime>();
            }
            var now = DateTime.UtcNow;
            var requestLog = _clientLogs[clientId];
            while (requestLog.Count > 0 && (now - requestLog.Peek()) > _timeWindow)
            {
                requestLog.Dequeue();
            }
            if (requestLog.Count < _maxRequests)
            {
                requestLog.Enqueue(now);
                return true;
            }
            return false;
        }

    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Load Balancer & Rate Limiting Simulation ===");

            var servers = new List<Server>
            {
                new Server(1),
                new Server(2),
                new Server(3)
            };

            var balancer = new LoadBalancer(servers);
            var rateLimiter = new RateLimiter(
                maxRequests: 3,
                timeWindow: TimeSpan.FromSeconds(10));

            while (true)
            {
                Console.Write("\nEnter client ID (or 'exit'): ");
                var clientId = Console.ReadLine();

                if (clientId == null || string.Equals(clientId, "exit", StringComparison.OrdinalIgnoreCase))
                    break;

                if (rateLimiter.IsRequestAllowed(clientId))
                {
                    balancer.DistributeRequest(clientId);
                }
                else
                {
                    Console.WriteLine($"[BLOCKED] {clientId} has exceeded rate limit.");
                }

                Thread.Sleep(500); // Optional delay for readability
            }
        }
    }

}