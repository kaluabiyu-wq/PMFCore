
// string subcity = null;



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

var register = service.MedicineRegister(medicineService,pharmaciesService);

Console.WriteLine($"Register:{register.MedicineId} in {register.PharmacyId}");


try
{
    service.MedicineRegister(null,pharmaciesService);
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
    new Medicine {Id ="M-006",GenericName ="Omeprazole",BrandName="Losec",Category ="Antacid"},
    new Medicine {Id ="M-007",GenericName ="Artemether/Lumefantrine",BrandName="Coartem",Category ="Antimalarial"},
    new Medicine {Id ="M-008",GenericName ="Cotrimoxazole",BrandName="Septrin",Category ="Antibiotic"},
    new Medicine {Id ="M-009",GenericName ="Diclofenac",BrandName="Voltaren",Category ="NSAID"},
    new Medicine {Id ="M-010",GenericName ="Ceftriaxone",BrandName="Rocephin",Category ="Antibiotic"},
    new Medicine {Id ="M-011",GenericName ="Salbutamol",BrandName="Ventolin",Category ="Bronchodilator"},

];

List<Pharmacies> pharmacies =
[
    new Pharmacies {Id ="P-024",Name ="Kenema",LicenseNumber ="002",PhoneNumber =0911223344,Location ="Bole",ReliablityScore = 78m},
new Pharmacies {Id ="P-025",Name ="Tekle Haymanot",LicenseNumber ="003",PhoneNumber = 0922334455 ,Location ="Kirkos",ReliablityScore = 92m},
new Pharmacies {Id ="P-026",Name ="Getu",LicenseNumber ="004",PhoneNumber = 0933445566 ,Location ="Yeka",ReliablityScore = 65m},
new Pharmacies {Id ="P-027",Name ="Mekedonia",LicenseNumber ="005",PhoneNumber = 0944556677 ,Location ="Arada",ReliablityScore = 88m},
new Pharmacies {Id ="P-028",Name ="Tsehay",LicenseNumber ="006",PhoneNumber = 0955667788 ,Location ="Lideta",ReliablityScore = 70m},
new Pharmacies {Id ="P-029",Name ="Hakim",LicenseNumber ="007",PhoneNumber = 0966778899 ,Location ="Kolfe Keranio",ReliablityScore = 81m},
new Pharmacies {Id ="P-030",Name ="Zewditu",LicenseNumber ="008",PhoneNumber = 0977889900 ,Location ="Gulele",ReliablityScore = 95m},
new Pharmacies {Id ="P-031",Name ="Nazret",LicenseNumber ="009",PhoneNumber = 0988990011 ,Location ="Nifas Silk-Lafto",ReliablityScore = 60m},
new Pharmacies {Id ="P-032",Name ="Ethio Health",LicenseNumber ="010",PhoneNumber = 0999001122 ,Location ="Akaky Kaliti",ReliablityScore = 73m},
new Pharmacies {Id ="P-033",Name ="Wollo",LicenseNumber ="011",PhoneNumber = 0900112233 ,Location ="Addis Ketema",ReliablityScore = 84m},
];


var highreliablity = pharmacies.Where(p => p.ReliablityScore >= 80m);
Console.WriteLine($"High Reliablity:{highreliablity.Count()}");

foreach (var p in highreliablity)

Console.WriteLine($" {p.Name}: {p.ReliablityScore}");

Console.WriteLine("Pharamacies in Desending Orders");
var pharmaciesrank = pharmacies.OrderByDescending(p => p.ReliablityScore).Select(p => new{p.Name,p.ReliablityScore});
foreach (var entry in pharmaciesrank)
Console.WriteLine($" {entry.Name}: {entry.ReliablityScore}");

var pharmaciesGroup = pharmacies.GroupBy(p =>p.ReliablityScore switch
{
      >= 80m => "High Reliability"  , >= 75m => "Medium Reliability",  >= 50m=> "Good Reliability", _=> "fail"
    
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
