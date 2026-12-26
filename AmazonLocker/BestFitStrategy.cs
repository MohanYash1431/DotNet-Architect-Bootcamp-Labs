using AmazonLocker.Models;

public class BestFitStrategy : ILockerAllocationStrategy
{
    public Locker SelectLocker(
        IReadOnlyList<Locker> lockers,
        Package package)
    {
        Locker? bestLocker = null;

        foreach (Locker locker in lockers)
        {
            if ((int)locker.Size < (int)package.Size)
            {
                continue;
            }

            if (bestLocker is null ||
                (int)locker.Size < (int)bestLocker.Size)
            {
                bestLocker = locker;
            }
        }

        if (bestLocker is null)
        {
            throw new InvalidOperationException(
                "No suitable locker available.");
        }

        return bestLocker;
    }

    // Remove this redundant method as it is already implemented above
}