using AmazonLocker.Models;

public class Locker
{
    public string LockerId { get; }
    public LockerSize Size { get; }
    public LockerStatus Status { get; private set; }
        = LockerStatus.Available;
    public Package?  CurrentPackage { get; private set; }
    public Locker(string lockerId, LockerSize size)
    {
        LockerId = lockerId;
        Size = size;
    }

    public bool Canfit(Package package)
    {
        return Status == LockerStatus.Available && Size >= package.Size;
    }

    public void Store(Package package)
    {
        if (!Canfit(package))
        {
            throw new InvalidOperationException("Package cannot fit in this locker.");
        }
        CurrentPackage = package;
        Status = LockerStatus.Occupied;
    }
    public void Release()
    {
        if (CurrentPackage == null)
        {
            throw new InvalidOperationException("No package to remove from this locker.");
        }
        CurrentPackage = null;
        Status = LockerStatus.Available;
    }   
}