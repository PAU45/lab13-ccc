using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Details
{
    [Key]
    public int IdDetails { get; set; } 
    public int Amount { get; set; }
    public float Price { get; set; }
    public float SubTotal { get; set; }


    public int Products_IdProducts { get; set; }
    [ForeignKey("Products_IdProducts")]
    public Products Product { get; set; } 


    public int Invoices_IdInvoices { get; set; }
    [ForeignKey("Invoices_IdInvoices")]
    public Invoices Invoice { get; set; } 
}