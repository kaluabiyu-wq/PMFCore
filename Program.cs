using System.Diagnostics;
using PmafsCore;




void PrintReliabilityScore(
    IEnumerable<IRank> ranks)
{
    Console.WriteLine("-- Ranks --");

    foreach (var rank in ranks)
    {
        Console.WriteLine(
            $"{rank.Label}: " + $"{rank.CalculateRankScore()}");
    }
}


IRank[] pharmacyRanks =
[
    new PharmacyRank
    {
        Label = "Betezata",
        Fresh = 50m,
        LastInventoryUpdate = 70m
    },

    new PharmacyRank
    {
        Label = "Amanuel",
        Fresh = 80m,
        LastInventoryUpdate = 75m
    }
];

PrintReliabilityScore(pharmacyRanks);

var registrationService = new InventoryService( new FreshnessEvaluator());


var medicineService =
    new Medicine
    {
        Id = "M-002",
        GenericName = "Amoxicillin",
        BrandName = "Amoxil",
        Category = "Antibiotic"
    };


var pharmacyService =
    new Pharmacy
    {
        Id = "P-023",
        Name = "Bethel Pharmacy",
        LicenseNumber = "001",
        PhoneNumber = "+251932100000",

        Location = new Location
        {
            Id = "L-023",
            Label = "Bole",
            Subcity = "Bole",
            Woreda = "03",
            City = "Addis Ababa",
            Latitude = 8.9806,
            Longitude = 38.7578
        },

        ReliabilityScore = 85m,
        FreshnessThresholdHours = 6,
        IsVerified = true,
        IsActive = true,
        RegisteredAt = DateTime.UtcNow
    };



var inventoryService =
    new Inventory
    {
        Id = "I-023",
        MedicineId = medicineService.Id,
        PharmacyId = pharmacyService.Id,
        Price = 525.56m,
        Status = InventoryStatus.Available,
        QuantityEstimate = 20,
        LastUpdatedAt = DateTime.UtcNow
    };



var register =
    registrationService.RegisterMedicine(
        medicineService,
        pharmacyService,
        inventoryService,
        currentInventoryCount: 0,
        maximumInventoryCapacity: 100);

Console.WriteLine(
    $"Register: {register.MedicineId} " +
    $"in {register.PharmacyId}");



try
{
    registrationService.RegisterMedicine(
        null,
        null,
        inventoryService,
        currentInventoryCount: 0,
        maximumInventoryCapacity: 100);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine(
        $"Guard caught: {ex.ParamName}");
}


List<Medicine> medicines =
[
    new Medicine
    {
        Id = "M-001",
        GenericName = "Paracetamol",
        BrandName = "Panadol",
        Category = "Analgesic",
        RequiresPrescription = false,
        IsActive = true
    },

    new Medicine
    {
        Id = "M-002",
        GenericName = "Amoxicillin",
        BrandName = "Amoxil",
        Category = "Antibiotic",
        RequiresPrescription = true,
        IsActive = true
    },

    new Medicine
    {
        Id = "M-003",
        GenericName = "Ibuprofen",
        BrandName = "Brufen",
        Category = "NSAID",
        RequiresPrescription = false,
        IsActive = true
    },

    new Medicine
    {
        Id = "M-004",
        GenericName = "Metformin",
        BrandName = "Glucophage",
        Category = "Antidiabetic",
        RequiresPrescription = true,
        IsActive = true
    },

    new Medicine
    {
        Id = "M-005",
        GenericName = "Amlodipine",
        BrandName = "Norvasc",
        Category = "Antihypertensive",
        RequiresPrescription = true,
        IsActive = true
    }
];


var bole =
    new Location
    {
        Id = "L-001",
        Label = "Bole",
        Subcity = "Bole",
        Woreda = "03",
        City = "Addis Ababa",
        Latitude = 8.9806,
        Longitude = 38.7578
    };


var kirkos =
    new Location
    {
        Id = "L-002",
        Label = "Kirkos",
        Subcity = "Kirkos",
        Woreda = "08",
        City = "Addis Ababa",
        Latitude = 9.0180,
        Longitude = 38.7610
    };


var yeka =
    new Location
    {
        Id = "L-003",
        Label = "Yeka",
        Subcity = "Yeka",
        Woreda = "10",
        City = "Addis Ababa",
        Latitude = 9.0300,
        Longitude = 38.8000
    };


var arada =
    new Location
    {
        Id = "L-004",
        Label = "Arada",
        Subcity = "Arada",
        Woreda = "01",
        City = "Addis Ababa",
        Latitude = 9.0340,
        Longitude = 38.7469
    };


var lideta =
    new Location
    {
        Id = "L-005",
        Label = "Lideta",
        Subcity = "Lideta",
        Woreda = "05",
        City = "Addis Ababa",
        Latitude = 9.0108,
        Longitude = 38.7480
    };


List<Pharmacy> pharmacies =
[
    new Pharmacy
    {
        Id = "P-024",
        Name = "Kenema Pharmacy",
        LicenseNumber = "l002",
        PhoneNumber = "+251911223344",
        Location = bole,
        ReliabilityScore = 78m,
        FreshnessThresholdHours = 4,
        IsVerified = true,
        IsActive = true,
        RegisteredAt = DateTime.UtcNow.AddDays(-100)
    },

    new Pharmacy
    {
        Id = "P-025",
        Name = "Tekle Haymanot Pharmacy",
        LicenseNumber = "l003",
        PhoneNumber = "+251922334455",
        Location = kirkos,
        ReliabilityScore = 92m,
        FreshnessThresholdHours = 5,
        IsVerified = true,
        IsActive = true,
        RegisteredAt = DateTime.UtcNow.AddDays(-120)
    },

    new Pharmacy
    {
        Id = "P-026",
        Name = "Getu Pharmacy",
        LicenseNumber = "l004",
        PhoneNumber = "+251933445566",
        Location = yeka,
        ReliabilityScore = 65m,
        FreshnessThresholdHours = 6,
        IsVerified = true,
        IsActive = true,
        RegisteredAt = DateTime.UtcNow.AddDays(-80)
    },

    new Pharmacy
    {
        Id = "P-027",
        Name = "Mekedonia Pharmacy",
        LicenseNumber = "l005",
        PhoneNumber = "+251944556677",
        Location = arada,
        ReliabilityScore = 88m,
        FreshnessThresholdHours = 6,
        IsVerified = true,
        IsActive = true,
        RegisteredAt = DateTime.UtcNow.AddDays(-70)
    },

    new Pharmacy
    {
        Id = "P-028",
        Name = "Tsehay Pharmacy",
        LicenseNumber = "l006",
        PhoneNumber = "+251955667788",
        Location = lideta,
        ReliabilityScore = 70m,
        FreshnessThresholdHours = 4,
        IsVerified = true,
        IsActive = true,
        RegisteredAt = DateTime.UtcNow.AddDays(-60)
    },

   
    new Pharmacy
    {
        Id = "P-029",
        Name = "Unverified Pharmacy",
        LicenseNumber = "l007",
        PhoneNumber = "+251966778899",
        Location = bole,
        ReliabilityScore = 95m,
        FreshnessThresholdHours = 5,
        IsVerified = false,
        IsActive = true,
        RegisteredAt = DateTime.UtcNow.AddDays(-20)
    }
];

List<Inventory> inventories1 =
[
       new Inventory
    {
        Id = "I-001",
        MedicineId = "M-001",
        PharmacyId = "P-024",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-1),
        Price = 45.00m,
        Status = InventoryStatus.Available,
        FreshnessStatus = DataFreshnessStatus.Fresh,
        QuantityEstimate = 50
    },

    new Inventory
    {
        Id = "I-002",
        MedicineId = "M-001",
        PharmacyId = "P-025",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-2),
        Price = 52.50m,
        Status = InventoryStatus.Available,
        FreshnessStatus = DataFreshnessStatus.Fresh,
        QuantityEstimate = 40
    },

    new Inventory
    {
        Id = "I-003",
        MedicineId = "M-001",
        PharmacyId = "P-026",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-3),
        Price = 48.84m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Expired,
        QuantityEstimate = 30
    },

    new Inventory
    {
        Id = "I-004",
        MedicineId = "M-001",
        PharmacyId = "P-027",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-2),
        Price = 54.47m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Fresh,
        QuantityEstimate = 60
    },

    new Inventory
    {
        Id = "I-005",
        MedicineId = "M-001",
        PharmacyId = "P-028",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-4),
        Price = 50.66m,
        Status = InventoryStatus.LimitedStock,
        FreshnessStatus = DataFreshnessStatus.Fresh,
   
        QuantityEstimate = 8
    },

    new Inventory
    {
        Id = "I-006",
        MedicineId = "M-002",
        PharmacyId = "P-024",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-2),
        Price = 120.00m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Stale,
   
        QuantityEstimate = 20
    },

    new Inventory
    {
        Id = "I-007",
        MedicineId = "M-002",
        PharmacyId = "P-025",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-1),
        Price = 119.72m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Stale,
   
        QuantityEstimate = 25
    },

    new Inventory
    {
        Id = "I-008",
        MedicineId = "M-002",
        PharmacyId = "P-026",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-3),
        Price = 103.25m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Fresh,
   
        QuantityEstimate = 15
    },

    new Inventory
    {
        Id = "I-009",
        MedicineId = "M-002",
        PharmacyId = "P-027",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-2),
        Price = 111.18m,
        Status = InventoryStatus.LimitedStock,
         FreshnessStatus = DataFreshnessStatus.Fresh,
   
        QuantityEstimate = 6
    },

    new Inventory
    {
        Id = "I-010",
        MedicineId = "M-002",
        PharmacyId = "P-028",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-5),
        Price = 123.22m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Fresh,
   
        QuantityEstimate = 12
    },


    new Inventory
    {
        Id = "I-011",
        MedicineId = "M-003",
        PharmacyId = "P-024",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-2),
        Price = 47.53m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Fresh,
   
        QuantityEstimate = 30
    },

    new Inventory
    {
        Id = "I-012",
        MedicineId = "M-003",
        PharmacyId = "P-025",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-1),
         FreshnessStatus = DataFreshnessStatus.Fresh,
   
        Price = 51.00m,
        Status = InventoryStatus.Available,
        QuantityEstimate = 25
    },

    new Inventory
    {
        Id = "I-013",
        MedicineId = "M-003",
        PharmacyId = "P-026",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-3),
        Price = 38.35m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Fresh,
   
        QuantityEstimate = 35
    },

    new Inventory
    {
        Id = "I-014",
        MedicineId = "M-003",
        PharmacyId = "P-027",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-2),
        Price = 50.94m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Fresh,
   
        QuantityEstimate = 20
    },

    new Inventory
    {
        Id = "I-015",
        MedicineId = "M-003",
        PharmacyId = "P-028",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-4),
        Price = 49.25m,
        Status = InventoryStatus.LimitedStock,
        QuantityEstimate = 7
    },

    new Inventory
    {
        Id = "I-016",
        MedicineId = "M-004",
        PharmacyId = "P-024",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-2),
        Price = 75.00m,
        Status = InventoryStatus.Available,
         FreshnessStatus = DataFreshnessStatus.Stale,
   
        QuantityEstimate = 20
    },

    new Inventory
    {
        Id = "I-017",
        MedicineId = "M-004",
        PharmacyId = "P-025",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-3),
        Price = 72.50m,
        Status = InventoryStatus.Available,
        QuantityEstimate = 30
    },

    new Inventory
    {
        Id = "I-018",
        MedicineId = "M-004",
        PharmacyId = "P-026",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-5),
        Price = 68.00m,
        Status = InventoryStatus.Available,
        QuantityEstimate = 15
    },
 
    new Inventory
    {
        Id = "I-019",
        MedicineId = "M-005",
        PharmacyId = "P-027",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-2),
        Price = 65.00m,
        Status = InventoryStatus.Available,
        QuantityEstimate = 25
    },

    new Inventory
    {
        Id = "I-020",
        MedicineId = "M-005",
        PharmacyId = "P-028",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-4),
        Price = 61.50m,
        Status = InventoryStatus.Available,
        QuantityEstimate = 20
    },

    new Inventory
    {
        Id = "I-021",
        MedicineId = "M-001",
        PharmacyId = "P-029",
        LastUpdatedAt = DateTime.UtcNow.AddHours(-1),
        Price = 15.00m,
        Status = InventoryStatus.Available,
        QuantityEstimate = 100
    }
];


var highReliability = pharmacies.Where( p => p.ReliabilityScore >= 80m);

Console.WriteLine(
    $"High Reliability: " +
    $"{highReliability.Count()}");

foreach (var p in highReliability)
{
    Console.WriteLine(
        $" {p.Name}: " +
        $"{p.ReliabilityScore}");
}
Console.WriteLine("\nPharmacies in Reliability Order");

var pharmaciesRank = pharmacies
        .OrderByDescending( p => p.ReliabilityScore)
        .Select(p => new
            {
                p.Name,
                p.ReliabilityScore
            });

foreach (var entry in pharmaciesRank)
{
    Console.WriteLine( $" {entry.Name}: " + $"{entry.ReliabilityScore}");
}
var pharmaciesGroup = pharmacies.GroupBy(p => p.ReliabilityScore switch
        { >= 80m => "High Reliability",>= 75m => "Medium Reliability",>= 50m => "Good Reliability", _ => "Fail"
         });

Console.WriteLine("\n-- Pharmacies Ranking --");

foreach (var item in pharmaciesGroup)
{
    Console.WriteLine(
        $"\n{item.Key} ({item.Count()})");

    foreach (var p in item)
    {
        Console.WriteLine(
            $"{p.Name} " +
            $"ReliabilityScore: " +
            $"{p.ReliabilityScore}");
    }
}


var inventoryByMedicine =inventories1.GroupBy(i => i.MedicineId);

foreach (var group in inventoryByMedicine)
{
    var medicineInfo =
        medicines.FirstOrDefault(
            m => m.Id == group.Key);

    Console.WriteLine(
        $"\nMedicine " + $"{medicineInfo?.GenericName ?? group.Key} " +
        $"({group.Key}) is available at:");

    foreach (var record in
             group.OrderBy(r => r.Price))
    {
        var pharmacy =
            pharmacies.FirstOrDefault(
                p => p.Id == record.PharmacyId);

        Console.WriteLine(
            $"  {pharmacy?.Name ?? record.PharmacyId} " +
            $"— {record.Price:C}");
    }
}

Console.WriteLine("\n");

var sw = Stopwatch.StartNew();

for (int i = 0; i < 5; i++)
{
    Thread.Sleep(300);
}

Console.WriteLine($"Blocking sequential: " + $"{sw.ElapsedMilliseconds}ms");


sw.Restart();

for (int i = 0; i < 5; i++)
{
    await Task.Delay(300);
}

Console.WriteLine($"Async sequential: " + $"{sw.ElapsedMilliseconds}ms");


sw.Restart();

var tasks =Enumerable.Range(0, 5).Select( _ => Task.Delay(300));

await Task.WhenAll(tasks);

Console.WriteLine($"Async parallel: " + $"{sw.ElapsedMilliseconds}ms");
 
Console.WriteLine("\n");

async Task<Medicine> FetchMedicineAsync(string id)
{
    Console.WriteLine($" Fetching {id} ....");

    await Task.Delay(300);

    var medicine = medicines.FirstOrDefault( m => m.Id == id);

    if (medicine is not null)
    {
        return medicine;
    }

    throw new InvalidOperationException(
        $"Medicine {id} was not found.");
}


async Task<Pharmacy> FetchPharmacyAsync(
    string id)
{
    Console.WriteLine($"\n Fetching {id}...");

    await Task.Delay(200);

    var pharmacy = pharmacies.FirstOrDefault(
            p => p.Id == id);

    if (pharmacy is not null)
    {
        return pharmacy;
    }

    throw new InvalidOperationException(
        $"Pharmacy {id} was not found.");
}


async Task<Inventory> FetchInventoryAsync(
    string pharmacyId,
    string medicineId)
{
    Console.WriteLine( $"\n Fetching " + $"{pharmacyId} {medicineId}...");

    await Task.Delay(300);

    var inventory = inventories1.FirstOrDefault(
            i => i.PharmacyId == pharmacyId && i.MedicineId == medicineId);

    if (inventory is not null)
    {
        return inventory;
    }

    throw new InvalidOperationException(
        $"Inventory not found for " +
        $"{medicineId} at {pharmacyId}.");
}


sw.Restart();

string[] medicineIds =[ "M-001","M-002","M-003","M-004","M-005"
];


string[] pharmacyIds =["P-024","P-025","P-026","P-027","P-028"];


(string MedicineId, string PharmacyId)[] inventoryIds =
[
    ("M-001", "P-024"),
    ("M-001", "P-025"),
    ("M-001", "P-026"),
    ("M-001", "P-027"),
    ("M-001", "P-028"),

    ("M-002", "P-024"),
    ("M-002", "P-025"),
    ("M-002", "P-026"),
    ("M-002", "P-027"),
    ("M-002", "P-028"),

    ("M-003", "P-024"),
    ("M-003", "P-025"),
    ("M-003", "P-026"),
    ("M-003", "P-027"),
    ("M-003", "P-028"),

    ("M-004", "P-024"),
    ("M-004", "P-025"),
    ("M-004", "P-026"),

    ("M-005", "P-027"),
    ("M-005", "P-028")
];


var medicineTask = medicineIds.Select( id => FetchMedicineAsync(id));

var pharmacyTask = pharmacyIds.Select( id => FetchPharmacyAsync(id));

var inventoryTask = inventoryIds.Select( pair => FetchInventoryAsync(pair.PharmacyId,  pair.MedicineId));


Medicine[] medicines1 = await Task.WhenAll( medicineTask);

Pharmacy[] pharmacies1 = await Task.WhenAll( pharmacyTask);

Inventory[] inventories = await Task.WhenAll(inventoryTask);


Console.WriteLine(  $"\nLoaded " + $"{medicines1.Length} medicines and " +
    $"{pharmacies1.Length} pharmacies " + $"in {sw.ElapsedMilliseconds}ms");


foreach (var p in pharmacies1)
{
    Console.WriteLine($"{p.Name} " + $"ReliabilityScore: " + $"{p.ReliabilityScore}");
}

Console.WriteLine("\n");

var medLookup =  medicines1.ToDictionary(m => m.Id);


var pharmacyLookup = pharmacies1.ToDictionary(p => p.Id);


var pharmacyRegistrationService = new InventoryService( new FreshnessEvaluator());


var registered = new List<InventoryRecord>();


sw.Restart();

foreach (var inv in inventories)
{
    var medicine1 =  medLookup[inv.MedicineId];

    var pharmacy = pharmacyLookup[inv.PharmacyId];

    var record = pharmacyRegistrationService.RegisterMedicine(
            medicine1,pharmacy,  inv,currentInventoryCount:
            pharmacy.RegisteredMedicineCount,
            maximumInventoryCapacity:100);
    pharmacy.RegisteredMedicineCount++;

    registered.Add(record);

    Console.WriteLine($"Registered: " + $"{medicine1.GenericName} " +
        $"at {pharmacy.Name} " + $"— {inv.Price:C}");
}

Console.WriteLine(
    "\nRegistration counts by pharmacy:");

foreach (var p in pharmacies)
{
    Console.WriteLine( $"  {p.Name}: " + $"{p.RegisteredMedicineCount}");
}

sw.Stop();

Console.WriteLine($"\nRegistration completed in " + $"{sw.ElapsedMilliseconds}ms");



Console.WriteLine("\nSeed data");

Console.WriteLine($"Medicines seeded       : {medicines.Count}");

Console.WriteLine($"Pharmacies seeded      : {pharmacies.Count}");

Console.WriteLine($"Inventory records      : {inventories1.Count}");

Console.WriteLine($"Async medicines loaded : {medicines1.Length}");

Console.WriteLine($"Async pharmacies loaded: {pharmacies1.Length}");

Console.WriteLine($"Async inventory loaded : {inventories.Length}");

Console.WriteLine($"Registered records     : {registered.Count}");



var searchService =
    new MedicineSearchService( new FreshnessEvaluator());

var searchResults =
    await searchService.SearchAsync(searchTerm: "Paracetamol", 
        userLatitude: 8.9850,
        userLongitude: 38.7600,
        medicines: medicines,
        pharmacies: pharmacies,
        inventories: inventories1);


Console.WriteLine("\nMedicine Search Results");


foreach (var result in searchResults)
{
    Console.WriteLine(
        $"\n{result.MedicineName} | " +
        $"\n{result.PharmacyName} | " +
        $"\n{result.Price:F2} ETB | " +
        $"\n{result.Status} | " +
        $"\n{result.Freshness} | " +
        $"\nReliability: {result.ReliabilityScore} | " +
        $"\nDistance: {result.DistanceKm:F2} km ");
}



var searchLog = new SearchLog(
    UserId: null,
    MedicineSearched: "Paracetamol",
    UserLatitude: 8.9850,
    UserLongitude: 38.7600,
    ResultCount: searchResults.Count,
    SearchedAt: DateTime.UtcNow);

Console.WriteLine($"Medicine searched: {searchLog.MedicineSearched}");

Console.WriteLine($"Result count:{searchLog.ResultCount}");

Console.WriteLine($"Searched at:{searchLog.SearchedAt:O}");
