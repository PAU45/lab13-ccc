namespace lab13.Request
{
    public class ProductRequestInsert
    {
        public string Name { get; set; } = string.Empty;
        public float Price { get; set; }
    }

    public class ProductRequestUpdate : ProductRequestInsert
    {
        public int IdProducts { get; set; }
    }
}
