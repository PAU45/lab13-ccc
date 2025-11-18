using Microsoft.EntityFrameworkCore;

public class StoreContext : DbContext
{

    public DbSet<Customers> Customers { get; set; }
    public DbSet<Products> Products { get; set; }
    public DbSet<Invoices> Invoices { get; set; }
    public DbSet<Details> Details { get; set; }

    public StoreContext(DbContextOptions<StoreContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ------------------------------------------------------------------------
        // Configuración de Filtros de Consulta Global (Eliminación Lógica)
        // Esto asegura que al consultar 'Products' o 'Customers', 
        // solo se devuelvan los registros que NO están marcados como eliminados (IsDeleted = false).
        // ------------------------------------------------------------------------
        modelBuilder.Entity<Products>().HasQueryFilter(p => !p.IsDeleted);
        modelBuilder.Entity<Customers>().HasQueryFilter(c => !c.IsDeleted);

        // Opcional: Configuración explícita de llaves foráneas y relaciones 
        // (aunque EF Core las inferirá con la convención de nombres anterior)
        modelBuilder.Entity<Invoices>()
            .HasOne(i => i.Customer)
            .WithMany(c => c.Invoices)
            .HasForeignKey(i => i.Customers_IdCustomers);

        modelBuilder.Entity<Details>()
            .HasOne(d => d.Invoice)
            .WithMany(i => i.Details)
            .HasForeignKey(d => d.Invoices_IdInvoices);

        modelBuilder.Entity<Details>()
            .HasOne(d => d.Product)
            .WithMany(p => p.Details)
            .HasForeignKey(d => d.Products_IdProducts);
    }
}