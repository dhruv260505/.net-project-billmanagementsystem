namespace BillManagementSystem.Models
{
    public class BillItem
    {
        public int Id { get; set; }

        public int BillId { get; set; }

        public int ProductId { get; set; }

        public decimal BuyingPrice { get; set; }

        public decimal SellingPrice { get; set; }

        public int SellingQuantity { get; set; }

        public int? StockBatchId { get; set; } // nullable when not tracking stock batch

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation
        public BillCustomerMapping? Bill { get; set; }
        public Product? Product { get; set; }
        public ProductStock? ProductStock { get; set; }
    }
}
