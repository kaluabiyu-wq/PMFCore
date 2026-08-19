namespace PmafsCore;


public enum InventoryStatus
{  Available,LimitedStock,OutOfStock }

public enum DataFreshnessStatus
{ 
     Fresh,Stale,Expired
}

public record InventoryRecord(string MedicineId,string PharmacyId,DateTime LastUpdatedAt);
public class Inventory
{
    public required string Id { get; set; }

    public required string MedicineId { get; set; }

    public required string PharmacyId { get; set; }

    private decimal _price;

    public decimal Price
    {
        get => _price;

        set
        {
            if (value <= 10m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Price must be greater than 10.");
            }

            _price = value;
        }
    }

    public InventoryStatus Status { get; set; }

    public int? QuantityEstimate { get; set; }

    public DateTime LastUpdatedAt { get; set; }

   
    public DataFreshnessStatus FreshnessStatus { get; set; }

    public string? Notes { get; set; }

    public string? UpdatedByUserId { get; set; }
}


public record InventoryHistory(
    string InventoryId,
    string MedicineId,
    string PharmacyId,
    InventoryStatus OldStatus,
    InventoryStatus NewStatus,
    decimal OldPrice,
    decimal NewPrice,
    DateTime ChangedAt,
    string ChangedByUserId
);

public record SearchLog(
    string? UserId,
    string MedicineSearched,
    double UserLatitude,
    double UserLongitude,
    int ResultCount,
    DateTime SearchedAt
);
 
public class Location
{
    public required string Id { get; set; }

    public required string Label { get; set; }

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public required string Subcity { get; set; }

    public required string Woreda { get; set; }

    public string City { get; set; } = "Addis Ababa";
}

public class Medicine
{
    public required string Id { get; set; }

    private string _genericName = string.Empty;

    public required string GenericName
    {
        get => _genericName;

        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "GenericName cannot be empty or whitespace.",
                    nameof(value));
            }

            _genericName = value.Trim();
        }
    }

    private string _brandName = string.Empty;

    public required string BrandName
    {
        get => _brandName;

        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "BrandName cannot be empty or whitespace.",
                    nameof(value));
            }

            _brandName = value.Trim();
        }
    }

    public required string Category { get; set; }

    public bool RequiresPrescription { get; set; }

    public bool IsActive { get; set; } = true;
}

public class Pharmacy
{
    public required string Id { get; set; }

    private string _name = string.Empty;

    public required string Name
    {
        get => _name;

        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "Pharmacy name cannot be empty or whitespace.",
                    nameof(value));
            }

            _name = value.Trim();
        }
    }

    public required string LicenseNumber { get; set; }

   
    public string PhoneNumber { get; set; } = string.Empty;

    public required Location Location { get; set; }

    private decimal _reliabilityScore;

    public decimal ReliabilityScore
    {
        get => _reliabilityScore;

        set
        {
            if (value is < 0m or > 100m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "ReliabilityScore must be between 0 and 100.");
            }

            _reliabilityScore = value;
        }
    }

    public int FreshnessThresholdHours { get; set; } = 6;

    public bool IsVerified { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime RegisteredAt { get; set; }
     public int RegisteredMedicineCount { get; set; }
}


public class User
{
    public required string Id { get; set; }

    private string _fullName = string.Empty;

    public required string FullName
    {
        get => _fullName;

        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    "FullName cannot be empty or whitespace.",
                    nameof(value));
            }

            _fullName = value.Trim();
        }
    }

    public required string Email { get; set; }

    public required string LocationId { get; set; }

    public DateTime CreatedAt { get; set; }
}