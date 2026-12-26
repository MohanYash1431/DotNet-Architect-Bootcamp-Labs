using AmazonLocker.Models;

public interface ILockerAllocationStrategy
{
    Locker SelectLocker(
        IReadOnlyList<Locker> lockers,
        Package package);
}