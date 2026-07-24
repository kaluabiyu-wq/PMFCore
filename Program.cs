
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



var inventory = new InventoryRecord ("M-001","P-021",250.45m,DateTime.UtcNow);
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