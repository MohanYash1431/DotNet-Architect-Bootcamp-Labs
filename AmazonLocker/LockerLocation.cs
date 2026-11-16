using AmazonLocker.Models;
using System;
using System.Collections.Generic;

public class LockerLocation
{
    public string LocationId { get; set; }
    public string Address { get; set; }

    public readonly List<Locker> Lockers = new();

    private readonly ILockerAllocationStrategy _allocationStrategy;

    public LockerLocation(
        string locationId,
        string address,
        ILockerAllocationStrategy allocationStrategy)
    {
        LocationId = locationId;
        Address = address;
        _allocationStrategy = allocationStrategy;
    }

    public void AddLocker(Locker locker)
    {
        Lockers.Add(locker);
    }

    public Locker FindAvailableLocker(Package package)
    {
        return _allocationStrategy.SelectLocker(Lockers, package);
    }

    public Locker GetLocker(string lockerId)
    {
        foreach (Locker locker in Lockers)
        {
            if (locker.LockerId == lockerId)
            {
                return locker;
            }
        }

        throw new InvalidOperationException("Locker not found.");
    }
}