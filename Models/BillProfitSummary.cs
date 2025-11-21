using System.ComponentModel.DataAnnotations.Schema;

namespace BillManagementSystem.Models
{
    public class BillProfitSummary
    {
        public int Id { get; set; }

        public int BillId { get; set; }
        public BillCustomerMapping Bill { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public decimal TotalBuyingPrice { get; set; }
        public decimal TotalSellingPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [NotMapped]
        public decimal Profit => TotalSellingPrice - TotalBuyingPrice;
    }
}
