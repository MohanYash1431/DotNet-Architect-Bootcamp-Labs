public class PickupCode
{
    public string Code { get; }
    
    public string PackageId { get;}

    public DateTimeOffset ExpiresAt { get;}

    public PickupCode(string code, string packageId, DateTimeOffset expiresAt)
    {
        Code = code;
        PackageId = packageId;
        ExpiresAt = expiresAt;
    }   

    public bool IsValid(string enteredCode)
    {
        return Code == enteredCode && DateTimeOffset.UtcNow <= ExpiresAt;
    }
    
}