namespace lab13.Request
{
    public class CustomerRequestInsert
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string DocumentNumber { get; set; } = string.Empty;
    }

    public class CustomerRequestUpdate : CustomerRequestInsert
    {
        public int IdCustomers { get; set; }
    }
}
