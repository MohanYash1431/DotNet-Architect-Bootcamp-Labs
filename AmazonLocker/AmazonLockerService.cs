using System.Security.Cryptography;
using AmazonLocker.Models;

public class AmazonLockerService
{
    private readonly Dictionary<string, LockerLocation> _locations = new();

    private readonly Dictionary<string, LockerAssignment> _assignments = new();

    public void AddLocation(LockerLocation location)
    {
        _locations.Add(location.LocationId, location);
    }

    public LockerAssignment AssignLocker(
        string locationId,
        Package package)
    {
        if (!_locations.TryGetValue(locationId, out var location))
        {
            throw new InvalidOperationException("Location not found.");
        }

        if (_assignments.ContainsKey(package.PackageId))
        {
            throw new InvalidOperationException(
                "Package already has a locker assignment.");
        }

        if (package.Status != PackageStatus.Created)
        {
            throw new InvalidOperationException(
                "Only a new package can be assigned.");
        }

        Locker locker = location.FindAvailableLocker(package);

        string code = RandomNumberGenerator
            .GetInt32(100000, 1000000)
            .ToString();

        var pickupCode = new PickupCode(
            code,
            package.PackageId,
            DateTimeOffset.UtcNow.AddHours(24)
        );

        var assignment = new LockerAssignment(
            package.PackageId,
            locker.LockerId,
            location.LocationId,
            pickupCode
        );

        locker.Store(package);
        package.Status = PackageStatus.Stored;

        _assignments.Add(package.PackageId, assignment);

        return assignment;
    }

    public bool PickupPackage(string packageId, string enteredCode)
    {
        if (!_assignments.TryGetValue(packageId, out var assignment))
        {
            return false;
        }

        if (!assignment.PickupCode.IsValid(enteredCode))
        {
            return false;
        }

        LockerLocation location = _locations[assignment.LocationId];
        Locker locker = location.GetLocker(assignment.LockerId);

        Package? package = locker.CurrentPackage;

        if (package is null || package.PackageId != packageId)
        {
            return false;
        }

        locker.Release();
        package.Status = PackageStatus.PickedUp;

        _assignments.Remove(packageId);

        return true;
    }
}