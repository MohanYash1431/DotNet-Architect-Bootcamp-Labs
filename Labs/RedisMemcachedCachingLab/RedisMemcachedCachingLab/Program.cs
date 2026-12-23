using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RedisMemcachedCachingLab
{
    class Program
    {
        static IDatabase redisCache;
        static Dictionary<string, string> memcachedSimulated = new();

        static async Task Main(string[] args)
        {
            Console.WriteLine("Caching with Redis and Memcached");

            var redis = ConnectionMultiplexer.Connect("127.0.0.1:6379");
            redisCache = redis.GetDatabase();

            while (true)
            {
                Console.WriteLine("\n1. Get from Redis");
                Console.WriteLine("2. Get from Memcached (Simulated)");
                Console.WriteLine("3. Insert to Redis");
                Console.WriteLine("4. Insert to Memcached (Simulated)");
                Console.WriteLine("5. Clear All");
                Console.WriteLine("6. Exit");
                Console.Write("Choose: ");

                var input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        await GetFromRedis();
                        break;
                    case "2":
                        GetFromMemcached();
                        break;
                    case "3":
                        await InsertToRedis();
                        break;
                    case "4":
                        InsertToMemcached();
                        break;
                    case "5":
                        await ClearAll();
                        break;
                    case "6":
                        return;
                }
            }
        }

        static async Task GetFromRedis()
        {
            Console.Write("Key to get: ");
            var key = Console.ReadLine();

            var value = await redisCache.StringGetAsync(key);
            Console.WriteLine(value.IsNullOrEmpty ? "[Redis] MISS" : $"[Redis] HIT: {value}");
        }

        static void GetFromMemcached()
        {
            Console.Write("Key to get: ");
            var key = Console.ReadLine();

            if (memcachedSimulated.ContainsKey(key))
                Console.WriteLine($"[Memcached] HIT: {memcachedSimulated[key]}");
            else
                Console.WriteLine("[Memcached] MISS");
        }

        static async Task InsertToRedis()
        {
            Console.Write("Key: ");
            var key = Console.ReadLine();

            Console.Write("Value: ");
            var value = Console.ReadLine();

            await redisCache.StringSetAsync(key, value);
            Console.WriteLine("[Redis] Cached!");
        }

        static void InsertToMemcached()
        {
            Console.Write("Key: ");
            var key = Console.ReadLine();

            Console.Write("Value: ");
            var value = Console.ReadLine();

            memcachedSimulated[key] = value;
            Console.WriteLine("[Memcached] Cached (Simulated)");
        }

        static async Task ClearAll()
        {
            memcachedSimulated.Clear();

            var endpoints = redisCache.Multiplexer.GetEndPoints();
            var server = redisCache.Multiplexer.GetServer(endpoints[0]);

            await server.FlushDatabaseAsync();

            Console.WriteLine("All caches cleared.");
        }
    }
}
