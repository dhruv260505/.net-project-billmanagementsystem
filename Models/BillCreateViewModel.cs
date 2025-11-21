namespace BillManagementSystem.Models
{
    public class BillCreateViewModel
    {
        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public List<BillItem> Products { get; set; }
    }
}
