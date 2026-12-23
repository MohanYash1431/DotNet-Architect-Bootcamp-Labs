using System;
using System.Collections.Generic;
using System.Text;

namespace ImageCDNLab.Services
{
    public class ImageCdnService
    {
        private readonly ImageOriginServer origin;
        private readonly ImageCache cache;

        private int hitCount = 0;
        private int missCount = 0;

        public ImageCdnService()
        {
            origin = new ImageOriginServer();
            cache = new ImageCache();
        }

        public string ServImage(string imageName)
        {
            if (cache.Contains(imageName))
            {
                hitCount++;
                return $"[CACHE HIT] {cache.Get(imageName)}";
            }

            // If the image is not in the cache, fetch it from the origin server
            var imageData = origin.FetchImage(imageName);

            if (imageData.StartsWith("[ERROR]"))
            {
                return imageData; // Return the error message from the origin server
            }

            missCount++;
            cache.Add(imageName, imageData);
            return $"[CACHE MISS] {imageData}";
        }

        public void ShowStats()
        {
            Console.WriteLine($"Cache Hits: {hitCount}, Cache Misses: {missCount}");
        }

        public void ClearCache()
        {
            cache.Clear();
            Console.WriteLine("Cache cleared.");
        }
    }
}
