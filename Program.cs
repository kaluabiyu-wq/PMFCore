
using System.Diagnostics;

string? subcity = "null";
// Console.WriteLine(subcity?.ToUpper());
string? woreda = subcity?.ToUpper();
Console.WriteLine($"subcity (Conditional):{woreda}");

string? latitude = null;

string Location = latitude ?? "Unassigned";

Console.WriteLine($"Location (Coalesced): {Location}");

latitude ??= "Sebategna";
Console.WriteLine($"Location (assigned):{latitude}");

double price = 456.099;
double totalPrice = price * 100_000;

decimal prices = 456.099m;
decimal totalPrices = prices * 100_000m;

Console.WriteLine($"Total price (double) : {totalPrice}");
Console.WriteLine($"Total price (decimal) : {totalPrices}");



var inventory = new InventoryRecord ("M-001","P-021",DateTime.UtcNow);
Console.WriteLine(inventory);



var medicine = new Medicine {Id = "m001",GenericName ="Paracetamol",BrandName ="Panadol",Category =" "};
Console.WriteLine($"Medicine:{medicine.GenericName}(Brand Name: {medicine.BrandName})");




void PrintReliablityScore(IEnumerable<IRank> ranks)
{
    Console.WriteLine("--Ranks--");
    foreach(var rank in ranks)
    {
        Console.WriteLine($"{rank.Label}:{rank.CalcualteRankscore()}");

    }
}

IRank[] Pharmacyranks = [
    new PharmacyRank { Label ="Betezata",Fresh = 50m,LastInventoryUpdate = 70m},
    new PharmacyRank { Label ="Amanuel",Fresh = 80m,LastInventoryUpdate = 75m}
];

PrintReliablityScore(Pharmacyranks);


var service = new InventoryService();

var medicineService = new Medicine { Id ="M-002",GenericName ="Amoxiciln",BrandName ="pan",Category ="high"};
var pharmaciesService = new Pharmacies {Id ="P-023",Name ="Bethel",LicenseNumber ="001",PhoneNumber = 09321000,Location ="bole",ReliablityScore = 85m};
var inventoryService = new Inventory {MedicineId =medicineService.Id, PharmacyId = pharmaciesService.Id,Price = 525.56m};
var register = service.MedicineRegister(medicineService,pharmaciesService,inventoryService);

Console.WriteLine($"Register:{register.MedicineId} in {register.PharmacyId}");


try
{
    service.MedicineRegister(null,null,inventoryService);
}
catch(ArgumentNullException ex)
{
    Console.WriteLine($"Guard caught:{ex.ParamName}");
}


List<Medicine> medicines =
[
    new Medicine {Id ="M-001",GenericName ="Paracetamol",BrandName="Panadol",Category ="Analgesic"},
    new Medicine {Id ="M-002",GenericName ="Amoxicillin",BrandName="Amoxil",Category ="Antibiotic"},
    new Medicine {Id ="M-003",GenericName ="Ibuprofen",BrandName="Brufen",Category ="NSAID"},
    new Medicine {Id ="M-004",GenericName ="Metformin",BrandName="Glucophage",Category ="Antidiabetic"},
    new Medicine {Id ="M-005",GenericName ="Amlodipine",BrandName="Norvasc",Category ="Antihypertensive"},

];

List<Pharmacies> pharmacies =
[
new Pharmacies {Id ="P-024",Name ="Kenema",LicenseNumber ="002",PhoneNumber = 0911223344,Location ="Bole",ReliablityScore = 78m},
new Pharmacies {Id ="P-025",Name ="Tekle Haymanot",LicenseNumber ="003",PhoneNumber = 0922334455 ,Location ="Kirkos",ReliablityScore = 92m},
new Pharmacies {Id ="P-026",Name ="Getu",LicenseNumber ="004",PhoneNumber = 0933445566 ,Location ="Yeka",ReliablityScore = 65m},
new Pharmacies {Id ="P-027",Name ="Mekedonia",LicenseNumber ="005",PhoneNumber = 0944556677 ,Location ="Arada",ReliablityScore = 88m},
new Pharmacies {Id ="P-028",Name ="Tsehay",LicenseNumber ="006",PhoneNumber = 0955667788 ,Location ="Lideta",ReliablityScore = 70m},
];

List<Inventory> inventories1 =
[
    new Inventory {MedicineId = medicines[0].GenericName, PharmacyId = pharmacies[0].Name, LastUpdatedAt = DateTime.UtcNow, Price = 45.00m},
    new Inventory {MedicineId = medicines[0].GenericName, PharmacyId = pharmacies[1].Name, LastUpdatedAt = DateTime.UtcNow, Price = 52.50m},
    new Inventory {MedicineId = medicines[0].GenericName, PharmacyId = pharmacies[2].Name, LastUpdatedAt = DateTime.UtcNow, Price = 26.84m},
    new Inventory {MedicineId = medicines[0].GenericName, PharmacyId = pharmacies[3].Name, LastUpdatedAt = DateTime.UtcNow, Price = 21.47m},
    new Inventory {MedicineId = medicines[0].GenericName, PharmacyId = pharmacies[4].Name, LastUpdatedAt = DateTime.UtcNow, Price = 23.66m},

    new Inventory {MedicineId = medicines[1].GenericName, PharmacyId = pharmacies[0].Name, LastUpdatedAt = DateTime.UtcNow, Price = 120.00m},
    new Inventory {MedicineId = medicines[1].GenericName, PharmacyId = pharmacies[1].Name, LastUpdatedAt = DateTime.UtcNow, Price = 119.72m},
    new Inventory {MedicineId = medicines[1].GenericName, PharmacyId = pharmacies[2].Name, LastUpdatedAt = DateTime.UtcNow, Price = 103.25m},
    new Inventory {MedicineId = medicines[1].GenericName, PharmacyId = pharmacies[3].Name, LastUpdatedAt = DateTime.UtcNow, Price = 111.18m},
    new Inventory {MedicineId = medicines[1].GenericName, PharmacyId = pharmacies[4].Name, LastUpdatedAt = DateTime.UtcNow, Price = 123.22m},

];

var highreliablity = pharmacies.Where(p => p.ReliablityScore >= 80m);
Console.WriteLine($"High Reliablity:{highreliablity.Count()}");

foreach (var p in highreliablity)

Console.WriteLine($" {p.Name}: {p.ReliablityScore}");

Console.WriteLine("Pharamacies in Reliablity Orders");
var pharmaciesrank = pharmacies.OrderByDescending(p => p.ReliablityScore).Select(p => new{p.Name,p.ReliablityScore});
foreach (var entry in pharmaciesrank)
Console.WriteLine($" {entry.Name}: {entry.ReliablityScore}");

var pharmaciesGroup = pharmacies.GroupBy(p =>p.ReliablityScore switch
{
      >= 80m => "High Reliability"  , >= 75m => "Medium Reliability",  >= 50m => "Good Reliability", _=> "fail"
    
});

Console.WriteLine($"\n -- Pharmacies Ranking ==");

foreach (var item in pharmaciesGroup)
{
    Console.WriteLine($"\n{item.Key}({item.Count()})");
    foreach(var p in item)
    {
        Console.WriteLine($"{p.Name} ReliablityScore:{p.ReliablityScore}");
    }
    
}

var inventoryByMedicine = inventories1.GroupBy(i => i.MedicineId);

foreach (var group in inventoryByMedicine)
{
    Console.WriteLine($"\n Medicine {group.Key} is available at:");
    foreach (var record in group.OrderBy(r => r.Price))
    {
        Console.WriteLine($"  {record.PharmacyId} — {record.Price:C}");
    }
}
 Console.WriteLine($"\n");

var sw = Stopwatch.StartNew();

for (int i=0; i<5; i++)
{
    Thread.Sleep(300);
}
Console.WriteLine($"Blocking sequntial: {sw.ElapsedMilliseconds}ms");

sw.Restart();
for(int i=0; i<5; i++)
{
    await Task.Delay(300);
}

Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");

 sw.Restart();

var tasks = Enumerable.Range(0,5).Select(_=>Task.Delay(300));
await Task.WhenAll(tasks);

Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");
 Console.WriteLine($"\n");


async Task<Medicine> FetChMedicineAsync(string id)
{
    Console.WriteLine($" Fetching {id} ....");
    await Task.Delay(300);
    return new Medicine
    {
        Id =id,
        GenericName =$"Medicine -{id}",
        BrandName = $"Medicine -{id}",
        Category = id switch
        {
           "M-001" => "Analgesic",
           "M-002" => "Antibiotic",
           "M-003" => "NSAID",
           "M-004" => "Antidiabetic",
           "M-005" => "Antihypertensive",
             _=>"unknown"
        }
    };
}



async Task<Pharmacies> FetchPharmaciesAsync(string id)
{
    Console.Write($"\n Fetching {id}...");
    await Task.Delay(200);
    return new Pharmacies
    {
        Id = id,
        Name = $"Phamracies -{id}",
        LicenseNumber = $"Phamracies -{id}",
        Location =$"Pharmacies -{id}",

        ReliablityScore = id switch
        {
            "P-024"=> 78m,
            "P-025" => 92m,
            "P-026" => 65m,
            "P-027" => 88m,
            "P-028" => 70m,
            _=> 50m
 
        }


    };
}

async Task<Inventory> FetchInventoryAsync(string pharmacyId,string medicineId)
{
    Console.WriteLine($"\n Fetching {pharmacyId} {medicineId}...");
    await Task.Delay(300);
    return new Inventory
    {
        PharmacyId = pharmacyId,
        MedicineId = medicineId,
    

      Price = (medicineId, pharmacyId) switch
{
    ("M-001", "P-024") => 45.00m,
    ("M-001", "P-025") => 52.50m,
    ("M-001", "P-026") => 26.84m,
    ("M-001", "P-027") => 21.47m,
    ("M-001", "P-028") => 23.66m,
    ("M-002", "P-024") => 120.00m,
    ("M-002", "P-025") => 119.72m,
    ("M-002", "P-026") => 103.25m,
    ("M-002", "P-027") => 111.18m,
    ("M-002", "P-028") => 123.22m,
    ("M-003", "P-024") => 47.53m,
    ("M-003", "P-025") => 51.00m,
    ("M-003", "P-026") => 38.35m,
    ("M-003", "P-027") => 50.94m,
    ("M-003", "P-028") => 49.25m,
     _ => 11m
    }

    };
}

sw.Restart();
string[] medicineIds = ["M-001", "M-002", "M-003", "M-004", "M-005"];
string[] pharmacyIds = ["P-024", "P-025", "P-026", "P-027", "P-028"];
(string MedicineId, string PharmacyId)[] inventoryIds =
[ ("M-001", "P-024"),("M-001", "P-025"),("M-001", "P-026"),("M-001", "P-027"),
  ("M-002", "P-024"),("M-002", "P-025"),("M-002", "P-026"),("M-002", "P-027"),("M-002", "P-028"),
  ("M-003", "P-024"),("M-003", "P-025"),("M-003", "P-026"),
];



var medicineTask = medicineIds.Select(id => FetChMedicineAsync(id));
var pharmacyTask = pharmacyIds.Select(id => FetchPharmaciesAsync(id));
var inventoryTask = inventoryIds.Select(((string MedicineId, string PharmacyId) pair) => FetchInventoryAsync(pair.PharmacyId, pair.MedicineId));

Medicine[] medicines1 = await Task.WhenAll(medicineTask);
Pharmacies[] pharmacies1 = await Task.WhenAll(pharmacyTask);
Inventory[] inventories = await Task.WhenAll(inventoryTask);

Console.WriteLine($"\nLoaded {medicines1.Length} medicines and {pharmacies1.Length} pharmacies in {sw.ElapsedMilliseconds}ms");

foreach(var p in pharmacies1)
{
    Console.WriteLine($"{p.Name} ReliablityScore:{p.ReliablityScore}");
}
  Console.WriteLine($"\n");

var medLookup = medicines.ToDictionary(m => m.Id);
var pharmacyLookup = pharmacies.ToDictionary(p => p.Id); 

var pharmacyService = new InventoryService();

var registered = new List<InventoryRecord>();

sw.Restart();

foreach (var inv in inventories)
{

        var medicine1 = medLookup[inv.MedicineId];
        var pharmacy = pharmacyLookup[inv.PharmacyId];         
        var record = pharmacyService.MedicineRegister(medicine1, pharmacy, inv);
        pharmacy.RegisteredMedicineCount++;                   
        registered.Add(record);
        Console.WriteLine($"Registered: {medicine.GenericName} at {pharmacy.Name} — {inv.Price:C}");
}

Console.WriteLine("\nRegistration counts by pharmacy:");
foreach (var p in pharmacies)
{
    Console.WriteLine($"  {p.Name}: {p.RegisteredMedicineCount}");
}
 sw.Stop();

