using AmazonLocker.Models;
using System;

// 1. Create the location with Best Fit allocation.
var location = new LockerLocation(
    "LOC1",
    "Indiranagar, Bengaluru",
    new BestFitStrategy()
);

// Add the largest locker first to demonstrate Best Fit.
location.AddLocker(new Locker("L3", LockerSize.Large));
location.AddLocker(new Locker("L1", LockerSize.Small));
location.AddLocker(new Locker("L2", LockerSize.Medium));

// 2. Register the location.
var service = new AmazonLockerService();
service.AddLocation(location);

// 3. Create a medium-sized package.
var package = new Package(
    "P101",
    "ORD501",
    LockerSize.Medium
);

// 4. Assign a locker and store the package.
LockerAssignment assignment =
    service.AssignLocker(location.LocationId, package);

Locker selectedLocker =
    location.GetLocker(assignment.LockerId);

string pickupCode = assignment.PickupCode.Code;

Console.WriteLine("=== Package Delivered ===");
Console.WriteLine($"Package ID: {package.PackageId}");
Console.WriteLine($"Assigned locker: {selectedLocker.LockerId}");
Console.WriteLine($"Locker size: {selectedLocker.Size}");
Console.WriteLine($"Locker status: {selectedLocker.Status}");
Console.WriteLine($"Package status: {package.Status}");
Console.WriteLine($"Pickup code: {pickupCode}");

// 5. Attempt pickup with an incorrect code.
Console.WriteLine("\n=== Incorrect Code ===");

bool incorrectAttempt =
    service.PickupPackage(package.PackageId, "000000");

Console.WriteLine($"Pickup successful: {incorrectAttempt}");
Console.WriteLine($"Locker status: {selectedLocker.Status}");

// 6. Pick up using the correct code.
Console.WriteLine("\n=== Correct Code ===");

bool collected =
    service.PickupPackage(package.PackageId, pickupCode);

Console.WriteLine($"Pickup successful: {collected}");
Console.WriteLine($"Package status: {package.Status}");
Console.WriteLine($"Locker status: {selectedLocker.Status}");

// 7. Attempt to reuse the same code.
Console.WriteLine("\n=== Reuse Code ===");

bool reused =
    service.PickupPackage(package.PackageId, pickupCode);

Console.WriteLine($"Pickup successful: {reused}");