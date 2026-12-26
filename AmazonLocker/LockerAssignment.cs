public class LockerAssignment
{
    public string PackageId { get; }
    public string LockerId { get; }
    public string LocationId { get; }
    public PickupCode PickupCode { get; }
    public LockerAssignment(string packageId, string lockerId, string locationId, PickupCode pickupCode)
    {
        PackageId = packageId;
        LockerId = lockerId;
        LocationId = locationId;
        PickupCode = pickupCode;
    }
}