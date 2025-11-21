namespace BillManagementSystem.Models
{
    public class BillEditViewModel
    {
        public int BillId { get; set; }
        public int CustomerId { get; set; }

        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public List<BillProductViewModel> BillProducts { get; set; }
    
   }

    public class BillProductViewModel
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }
        public int SellingQuantity { get; set; }
        public decimal SellingPrice { get; set; }
    }
}
