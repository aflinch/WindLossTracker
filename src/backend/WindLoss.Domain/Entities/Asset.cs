using WindLoss.Domain.Enums;

namespace WindLoss.Domain.Entities;

public class Asset
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = default!;
    public AssetType Type { get; private set; }
    public double CapacityMw { get; private set; }
    public string? Location { get; private set; }
    public AssetStatus Status { get; private set; }
    public DateTime CommissionedUtc { get; private set; }
    
    private Asset() { }
    
    public Asset(string name, AssetType type, double capacityMw, string? location = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Asset name cannot be null or whitespace.", nameof(name));
        if (capacityMw <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacityMw), "Capacity must be greater than zero.");
        
        Id = Guid.NewGuid();
        Name = name;
        Type = type;
        CapacityMw = capacityMw;
        Location = location;
        Status = AssetStatus.Active;
        CommissionedUtc = DateTime.UtcNow;
    }
}