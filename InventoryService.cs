

using PmafsCore;

public class InventoryCapacityReachedException : Exception
{
    public string PharmacyId { get; }

    public InventoryCapacityReachedException( string pharmacyId,string message)
        : base(message)
    {
        PharmacyId = pharmacyId;
    }
}
public interface IRank
{
    string Label { get; }

    decimal CalculateRankScore();
}

public class PharmacyRank : IRank
{
    public required string Label { get; set; }

    public decimal Fresh { get; set; }

    public decimal LastInventoryUpdate { get; set; }

    public decimal CalculateRankScore()
    {
        return (Fresh + LastInventoryUpdate) / 2m;
    }
}

public record MedicineSearchResult(
    string MedicineId,
    string MedicineName,
    string PharmacyId,
    string PharmacyName,
    decimal Price,
    InventoryStatus Status,
    DataFreshnessStatus Freshness,
    decimal ReliabilityScore,
    double DistanceKm,
    decimal RankingScore
); 

public interface IFreshnessEvaluator
{
    DataFreshnessStatus Calculate( DateTime lastUpdatedAt, int thresholdHours);
}

public class FreshnessEvaluator : IFreshnessEvaluator
{
    public DataFreshnessStatus Calculate(
        DateTime lastUpdatedAt,
        int thresholdHours)
    {
        if (thresholdHours <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(thresholdHours), "Freshness threshold must be greater than zero.");
        }

        var age = DateTime.UtcNow - lastUpdatedAt;

        if (age.TotalHours <= thresholdHours)
        {
            return DataFreshnessStatus.Fresh;
        }

        if (age.TotalHours <= thresholdHours * 2)
        {
            return DataFreshnessStatus.Stale;
        }

        return DataFreshnessStatus.Expired;
    }
}

public class InventoryService
{
    private readonly IFreshnessEvaluator _freshnessEvaluator;

    public InventoryService(
        IFreshnessEvaluator freshnessEvaluator)
    {
        _freshnessEvaluator =
            freshnessEvaluator
            ?? throw new ArgumentNullException(
                nameof(freshnessEvaluator));
    }

    public InventoryRecord RegisterMedicine(
        Medicine? medicine,
        Pharmacy? pharmacy,
        Inventory? inventory,
        int currentInventoryCount,
        int maximumInventoryCapacity,
        Action<Medicine>? onRegistered = null)
    {
        if (medicine is null)
        {
            throw new ArgumentNullException(nameof(medicine));
        }

        if (pharmacy is null)
        {
            throw new ArgumentNullException(nameof(pharmacy));
        }

        if (inventory is null)
        {
            throw new ArgumentNullException(nameof(inventory));
        }

        if (currentInventoryCount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(currentInventoryCount),
                "Current inventory count cannot be negative.");
        }

        if (maximumInventoryCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maximumInventoryCapacity),
                "Maximum inventory capacity must be greater than zero.");
        }

        if (currentInventoryCount >= maximumInventoryCapacity)
        {
            throw new InventoryCapacityReachedException(
                pharmacy.Id,
                $"Pharmacy '{pharmacy.Name}' has reached " +
                $"its inventory capacity.");
        }

          if (inventory.MedicineId != medicine.Id)
        {
            throw new InvalidOperationException(
                "Inventory MedicineId does not match the medicine.");
        }

        if (inventory.PharmacyId != pharmacy.Id)
        {
            throw new InvalidOperationException(
                "Inventory PharmacyId does not match the pharmacy.");
        }

     
        inventory.FreshnessStatus = _freshnessEvaluator.Calculate(
             inventory.LastUpdatedAt,pharmacy.FreshnessThresholdHours);

    
        var rank = pharmacy.ReliabilityScore switch
            {
                >= 80m => "High Reliability",
                >= 75m => "Medium Reliability",
                >= 50m => "Good Reliability",
                _ => "Low Reliability"
            };

        Console.WriteLine($"{pharmacy.Name} is classified as {rank}.");
         onRegistered?.Invoke(medicine);

      
        return new InventoryRecord(medicine.Id,pharmacy.Id,DateTime.UtcNow);
    }
}


public class MedicineSearchService
{
    private readonly IFreshnessEvaluator _freshnessEvaluator;

    public MedicineSearchService(
        IFreshnessEvaluator freshnessEvaluator)
    {
        _freshnessEvaluator = freshnessEvaluator ?? throw new ArgumentNullException(
                  nameof(freshnessEvaluator));
    }

    public async Task<List<MedicineSearchResult>> SearchAsync(
        string searchTerm,
        double userLatitude,
        double userLongitude,
        IEnumerable<Medicine> medicines,
        IEnumerable<Pharmacy> pharmacies,
        IEnumerable<Inventory> inventories)
    {
            if (string.IsNullOrWhiteSpace(searchTerm))
        {
            throw new ArgumentException( "Search term cannot be empty.",
                nameof(searchTerm));
        }

        if (medicines is null)
        {
            throw new ArgumentNullException(nameof(medicines));
        }

        if (pharmacies is null)
        {
            throw new ArgumentNullException(nameof(pharmacies));
        }

        if (inventories is null)
        {
            throw new ArgumentNullException(nameof(inventories));
        }

        var medicineTask = Task.Run(() => medicines.Where(m => m.IsActive).ToList());

        var pharmacyTask = Task.Run(() => pharmacies
                .Where(p =>p.IsActive && p.IsVerified)
                .ToList());

        var inventoryTask = Task.Run(() =>
            inventories.ToList());

        await Task.WhenAll(medicineTask,pharmacyTask,inventoryTask);

        var medicineList = await medicineTask;
        var pharmacyList = await pharmacyTask;
        var inventoryList = await inventoryTask;

      
        var matchingMedicines =medicineList
                .Where(m => m.GenericName.Contains(
                        searchTerm,StringComparison.OrdinalIgnoreCase) ||
                    m.BrandName.Contains(searchTerm,StringComparison.OrdinalIgnoreCase))
                .ToList();

    
        var candidates = from inventory in inventoryList

            join medicine in matchingMedicines
                on inventory.MedicineId equals medicine.Id

            join pharmacy in pharmacyList
                on inventory.PharmacyId equals pharmacy.Id

            where inventory.Status is InventoryStatus.Available
                or InventoryStatus.LimitedStock

            select new
            {
                Inventory = inventory,
                Medicine = medicine,
                Pharmacy = pharmacy
            };

        var results =
            new List<MedicineSearchResult>();

          foreach (var candidate in candidates)
        {
            var freshness = _freshnessEvaluator.Calculate( candidate.Inventory.LastUpdatedAt,
                    candidate.Pharmacy.FreshnessThresholdHours);

            candidate.Inventory.FreshnessStatus = freshness;

            if (freshness == DataFreshnessStatus.Expired)
            {
                continue;
            }

            var distance =
                CalculateDistanceKm( userLatitude,userLongitude,
                    candidate.Pharmacy.Location.Latitude,
                    candidate.Pharmacy.Location.Longitude);

            var rankingScore =
                CalculateRankingScore(
                    distance,freshness,
                    candidate.Pharmacy.ReliabilityScore,
                    candidate.Inventory.Price);

            results.Add(
                new MedicineSearchResult(
                    candidate.Medicine.Id,
                    candidate.Medicine.GenericName,
                    candidate.Pharmacy.Id,
                    candidate.Pharmacy.Name,
                    candidate.Inventory.Price,
                    candidate.Inventory.Status,
                    freshness,
                    candidate.Pharmacy.ReliabilityScore,
                    distance,
                    rankingScore));
        }

        return results
            .OrderByDescending(
                result => result.RankingScore)
            .ThenBy(
                result => result.DistanceKm)
            .ThenBy(
                result => result.Price)
            .ToList();
    }

    private static decimal CalculateRankingScore(
        double distanceKm,
        DataFreshnessStatus freshness,
        decimal reliability,
        decimal price)
    {
        var safeDistance =
            Math.Max(distanceKm, 0.1);

        var distanceScore =
            1m / (decimal)safeDistance;

        var freshnessScore =
            freshness switch
            {
                DataFreshnessStatus.Fresh => 1.0m,
                DataFreshnessStatus.Stale => 0.5m,
                DataFreshnessStatus.Expired => 0m,
                _ => 0m
            };

        var reliabilityScore =
            reliability / 100m;

        var priceScore =
            1m / Math.Max(price, 1m);

        return (distanceScore * 0.35m) + (freshnessScore * 0.30m) +
               (reliabilityScore * 0.25m)+(priceScore * 0.10m);
    }

    private static double CalculateDistanceKm(
        double latitude1,double longitude1,
        double latitude2,double longitude2)
    {
        const double earthRadiusKm = 6371.0;

        var dLatitude = DegreesToRadians( latitude2 - latitude1);

        var dLongitude = DegreesToRadians(longitude2 - longitude1);

        var lat1 = DegreesToRadians(latitude1);

        var lat2 = DegreesToRadians(latitude2);

        var a = Math.Sin(dLatitude / 2) * Math.Sin(dLatitude / 2)
            + Math.Cos(lat1) * Math.Cos(lat2) * Math.Sin(dLongitude / 2)
            * Math.Sin(dLongitude / 2);

        var c =2 * Math.Atan2(Math.Sqrt(a),Math.Sqrt(1 - a));

        return earthRadiusKm * c;
    }

    private static double DegreesToRadians(  double degrees)
    {
        return degrees * Math.PI /180.0;
    }
}