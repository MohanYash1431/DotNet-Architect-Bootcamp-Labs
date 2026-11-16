namespace AmazonLocker.Models;

public class Package
{
   public string PackageId { get; set; }
   public string OrderId { get; set; }
   public LockerSize Size { get; set; }
   public PackageStatus Status { get; set; }    

   public Package(string packageId, string orderId, LockerSize lockerSize)
   {
       PackageId = packageId;
       OrderId = orderId;
       Size = lockerSize;
       Status = PackageStatus.Created;
   }

}