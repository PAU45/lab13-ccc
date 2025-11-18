
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Customers
    {
        [Key]
        public int IdCustomers { get; set; } // PK
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DocumentNumber { get; set; }

        // Propiedad para eliminación lógica (Paso 11)
        public bool IsDeleted { get; set; } = false;

        // Relación 1:N con Invoices
        public ICollection<Invoices> Invoices { get; set; }
    }

