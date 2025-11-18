using WEBAPIC.Response;
namespace lab13.Response

{
    public class DetailResponse
    {
        public int IdDetail { get; set; }
        public int Amount { get; set; }
        public float Price { get; set; }
        public float SubTotal { get; set; }

        public InvoiceResponse InvoiceInfo { get; set; } = null!;
        public ProductResponse ProductInfo { get; set; } = null!;
    }
}
