
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Invoices
{
    [Key]
    public int IdInvoices { get; set; }
    public DateTime Date { get; set; }
    public string InvoiceNumber { get; set; }
    public float Total { get; set; }

   
    public int Customers_IdCustomers { get; set; }
    [ForeignKey("Customers_IdCustomers")]
    public Customers Customer { get; set; } 

    
    public ICollection<Details> Details { get; set; }
}