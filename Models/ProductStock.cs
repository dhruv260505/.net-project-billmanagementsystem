namespace BillManagementSystem.Models
{
    public class ProductStock
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public DateTime AddedDate { get; set; }

        public int Quantity { get; set; }

        public int RemainingQty { get; set; }

        public decimal BuyingPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? LastModifiedAt { get; set; }

        // Navigation
        public Product? Product { get; set; }
    }
}
