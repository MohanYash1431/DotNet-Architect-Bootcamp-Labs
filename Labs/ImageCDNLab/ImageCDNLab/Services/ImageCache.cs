using System;
using System.Collections.Generic;
using System.Text;

namespace ImageCDNLab.Services
{
    public class ImageCache
    {
        private readonly Dictionary<string, string> cache = new();

        public bool Contains(string imageName)
        {
            return cache.ContainsKey(imageName);
        }

        public string Get(string imageName)
        {
            return cache[imageName];
        }

        public void Add(string imageName, string imageData)
        {
            cache[imageName] = imageData;
        }

        public void Clear()
        {
            cache.Clear();
        }
    }
}
