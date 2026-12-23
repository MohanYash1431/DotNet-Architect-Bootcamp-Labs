using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace ImageCDNLab.Services
{
    public class ImageOriginServer
    {
        //Hardcode full path to the image origin server for now

        // We make readonly so that it cannot be changed after initialization.
        private readonly string basepath  = @"C:\Users\Mohan\source\repos\ArchitectLabs\Labs\ImageCDNLab\ImageCDNLab\OriginImages";

        public string FetchImage(string imageName)
        {
            // Combine the base path with the image name to get the full path to the image
            var fullPath = Path.Combine(basepath, imageName);

            // Check if the file exists at the specified path       
            if (!File.Exists(fullPath))
            {
                return $"[ERROR] Image {imageName} not found in the origin server.";
            }

            Thread.Sleep(1000); // Simulate a delay in fetching the image from the origin server

            var bytes = File.ReadAllBytes(fullPath);// Read the image file as a byte array
            var base64 = Convert.ToBase64String(bytes);// Convert the byte array to a Base64 string

            return $"[IMAGE:{imageName}] (Base64 content , {bytes.Length} bytes)"; // Return the Base64 string representation of the image
        }
    }
}
