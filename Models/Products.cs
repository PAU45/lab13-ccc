
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Products
{
    [Key]
    public int IdProducts { get; set; } 
    public string Name { get; set; }
    public float Price { get; set; }

   
    public bool IsDeleted { get; set; } = false;

   
    public ICollection<Details> Details { get; set; }
}