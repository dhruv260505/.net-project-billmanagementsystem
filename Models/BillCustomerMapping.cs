namespace BillManagementSystem.Models
{
    public class BillCustomerMapping
    {
        public int BillId { get; set; }

        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal RemainingAmount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public Customer? Customer { get; set; }
        public List<BillItem>? BillItems { get; set; }
    }
}
