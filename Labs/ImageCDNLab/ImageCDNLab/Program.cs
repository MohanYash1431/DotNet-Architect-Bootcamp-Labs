using ImageCDNLab.Services;

var cdn = new ImageCdnService();

Console.WriteLine("Image CDN Simulation (Disk-Based)");

while(true)
{
    Console.WriteLine("\n1. Request Image");
    Console.WriteLine("2. Show Cache Stats");
    Console.WriteLine("3. Clear Cache");
    Console.WriteLine("4. Exit");
    Console.Write("Enter your choice: ");

    var choice = Console.ReadLine();

    if(choice == "1")
    {
        Console.Write("Enter image name (e.g., image1.jpg): ");
        var imageName = Console.ReadLine();
        var result = cdn.ServImage(imageName);
        Console.WriteLine(result);
    }
    else if (choice == "2")
    {
        cdn.ShowStats();
    }
    else if (choice == "3")
    {
        cdn.ClearCache();
    }
    else if (choice == "4")
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid choice. Please try again.");
    }
}