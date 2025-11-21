namespace BillManagementSystem.Models
{
    public class SupplierInvoice
    {
        public int InvoiceId { get; set; }

        public int SupplierId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public DateTime InvoiceDate { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal RemainingAmount { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime? LastModifiedAt { get; set; }

        // Navigation Properties
        public Supplier Supplier { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
