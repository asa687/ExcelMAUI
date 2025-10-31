using System.ComponentModel.DataAnnotations.Schema;

public class Asset {

    [Column("Sn.")]
    public int Sn { get; set; }  
    [Column("Description")]
    public String Description { get; set; }  
    [Column("Year of Purchase")]
    public int YearOfPurchase { get; set; } 
    [Column("Quantity")]
    public int Quantity { get; set; } 
    [Column("Unit Price")]
    public int UnitPrice { get; set; }  
    [Column("Total")]
    public int Total { get; set; }   
    [Column("NBV")]
    public List<int> NBV { get; set; } 





}