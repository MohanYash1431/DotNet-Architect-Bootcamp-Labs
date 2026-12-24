using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace ConsistentHashingLab
{
    class ServerNode
    {
        public string Name { get; }

        public ServerNode(string name) => Name = name;

        public override string ToString() => Name;
    }

    class ConsistentHashRing
    {
        private SortedDictionary<int, ServerNode> ring = new();
        private int virtualNodes = 3;

        public void AddNode(ServerNode node)
        {
            for (int i = 0; i < virtualNodes; i++)
            {
                int hash = GetHash(node.Name + "_VN" + i);
                ring[hash] = node;
            }

            Console.WriteLine($"Added node: {node.Name} with {virtualNodes} virtual nodes.");
        }

        public void RemoveNode(ServerNode node)
        {
            for (int i = 0; i < virtualNodes; i++)
            {
                int hash = GetHash(node.Name + "_VN" + i);
                ring.Remove(hash);
            }

            Console.WriteLine($"Removed node: {node.Name}");
        }

        public ServerNode GetNode(string key)
        {
            int hash = GetHash(key);

            foreach (var kv in ring)
            {
                if (hash <= kv.Key)
                    return kv.Value;
            }

            return ring.First().Value; // Wrap around
        }

        public void ShowRing()
        {
            Console.WriteLine("Hash Ring:");

            foreach (var kv in ring)
            {
                Console.WriteLine($"{kv.Key} → {kv.Value}");
            }
        }

        private int GetHash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));

            return BitConverter.ToInt32(bytes, 0) & 0x7FFFFFFF;
        }
    }

    class Program
    {
        static ConsistentHashRing ring = new();

        static void Main(string[] args)
        {
            Console.WriteLine("Consistent Hashing Simulation");

            while (true)
            {
                Console.WriteLine("\n1. Add Node");
                Console.WriteLine("2. Remove Node");
                Console.WriteLine("3. Map Key to Node");
                Console.WriteLine("4. Show Hash Ring");
                Console.WriteLine("5. Exit");
                Console.Write("Choose: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Node name: ");
                        var name = Console.ReadLine();
                        ring.AddNode(new ServerNode(name));
                        break;

                    case "2":
                        Console.Write("Node name: ");
                        var rname = Console.ReadLine();
                        ring.RemoveNode(new ServerNode(rname));
                        break;

                    case "3":
                        Console.Write("Enter key: ");
                        var key = Console.ReadLine();
                        var node = ring.GetNode(key);
                        Console.WriteLine($"Key '{key}' maps to node '{node}'");
                        break;

                    case "4":
                        ring.ShowRing();
                        break;

                    case "5":
                        return;
                }
            }
        }
    }
}
