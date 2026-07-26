public class InventoryService
{
    public InventoryRecord MedicineRegister(Medicine? medicine1,Pharmacies? pharmacies,Inventory? inventory1)
    {
        if(medicine1 is null)
        throw new ArgumentNullException(nameof(medicine1));
        if(pharmacies is null)
        throw new ArgumentNullException(nameof(pharmacies));
        if(inventory1.Price <= 10)
        throw new InvalidOperationException("Price is must be greater than 10");



         var rank = pharmacies.ReliablityScore switch
         {
          >= 80m => "High Reliability"  , >= 75m => "Medium Reliability",  >= 50m => "Good Reliability", _=> "fail"
         };

         Console.WriteLine($"{pharmacies.Name} is in {rank}");

        return new InventoryRecord(medicine1.Id,pharmacies.Id,DateTime.UtcNow);
        
        
    }
    


}