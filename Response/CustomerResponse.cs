namespace lab13.Response

{
    public class CustomerResponse
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }
}
