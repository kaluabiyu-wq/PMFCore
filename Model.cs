

using System.Security.Cryptography.X509Certificates;

public record InventoryRecord(string MedicineId,string PharmacyId,DateTime LastUpdatedAt);
public class Inventory
{
   
    public string MedicineId {get;set;} = string.Empty;
    public string PharmacyId {get;set;} = string.Empty;
    private decimal _price;

    public required decimal Price {
    get => _price;
    set
        {
            if(value <= 10)
            throw new ArgumentOutOfRangeException("price must be greater than 10");
            _price = value; 

            
        }
    
    }
    public  DateTime LastUpdatedAt {get;set;}

    public enum QuantityEstimate { Available,OutOfStock,LimitedStock}
   
    public enum Status {Fresh , Stale, Expired} 
}

public class Medicine
{
    
  public required string Id {get;set;}
  public required string GenericName {
    get;
    set => field =!string.IsNullOrWhiteSpace(value)
    ? value
    :throw new ArgumentException("GenericName Cannot be empty or WhiteSpace.",nameof(value));
    
    }

  public required string BrandName {get;
    set => field =!string.IsNullOrWhiteSpace(value)
    ? value
    :throw new ArgumentException("BrandName Cannot be empty or WhiteSpace.",nameof(value));
    
    }
  public required string Category {get;set;}

 

  public bool IsActive {get;set;}

}

public class  Pharmacies
{
    public required string Id {get;set;}

    public required string Name { get;
    set => field =!string.IsNullOrWhiteSpace(value)
    ? value
    :throw new ArgumentException("Name Cannot be empty or WhiteSpace.",nameof(value));
    
    }
    public required string LicenseNumber {get;set;}
      
    public  int PhoneNumber {get;set;}

    public required string Location {get;set;}
       
    public  required decimal ReliablityScore {
        
        get;
        
        set => field = value is >= 1 and <= 100
        ? value 
        :throw new ArgumentOutOfRangeException(nameof(value),"ReliablityScore must be between 1 and 100");

        }

    public int Fresh {
      get;
        
        set => field = value is >= 1 and <= 5
        ? value 
        :throw new ArgumentOutOfRangeException(nameof(value),"Fresh must be between 1 and 6");

        }

    public int RegisteredMedicineCount{get;set;}
    public DateTime LastInventoryUpdateAt {get;set;}

    public DateTime RegisteredAt {get;set;}



}

public class User
{
    public required string Id {get;set;}
    public required string FullName {
        get;
        set => field = !string.IsNullOrWhiteSpace(value)
        ? value 
        :throw new ArgumentException("Name Cannot be empty or WhiteSpace.",nameof(value));
    
    }

    public string Email {get; set;}

    public required string LocationId {get;set;}

    public DateTime CreatedAt;


}

public class Location
{
    public required string Id {get;set;}
    public required string Label {get;set;}

    public required string Subcity {get;set;}

    public required string Woreda {get;set;}


}


public interface IRank
{
    string Label {get;}
    decimal CalcualteRankscore();


}

public class PharmacyRank : IRank
{
    public required string Label {get;set;}
    public required decimal Fresh {get;set;}

    public required decimal LastInventoryUpdate {get;set;}

    

    public  decimal ReliabilityScore {get;set;}


    public decimal CalcualteRankscore()
    {
        decimal Score;
       
       Score = (Fresh * 0.5m) + (LastInventoryUpdate * 0.5m);
        if(Score >= 75m && Score <= 100m)
           return ReliabilityScore = 1;
        if(Score >=50m && Score <= 74m)
         return ReliabilityScore = 2;
        if(Score >=25m && Score <= 49m)
        return ReliabilityScore = 3;

    return ReliabilityScore;
    }


}

