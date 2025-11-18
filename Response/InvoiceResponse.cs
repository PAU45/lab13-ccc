using lab13.Response;


namespace WEBAPIC.Response
{
    public class InvoiceResponse
    {
        public int IdInvoice { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public float Total { get; set; }

        // Relación
        public CustomerResponse Customer { get; set; } = null!;
    }
}
