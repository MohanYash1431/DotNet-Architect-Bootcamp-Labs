namespace AmazonLocker.Models;

public enum LockerSize
{
    Small = 1,  
    Medium = 2,
    Large = 3           
}

public enum LockerStatus
{
    Available,
    Occupied,
    OutOfService
}

public enum PackageStatus
{
    Created,
    Stored,
    PickedUp,
    Expired
}
