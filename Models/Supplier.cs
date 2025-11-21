namespace BillManagementSystem.Models
{
    public class Supplier
    {
        public int Id { get; set; }

        public string SupplierName { get; set; } = null!;

        public string SupplierMobileNumber { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? LastModifiedAt { get; set; }
    }
}
