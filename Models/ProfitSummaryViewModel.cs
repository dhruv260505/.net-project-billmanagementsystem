using System.ComponentModel.DataAnnotations;

namespace BillManagementSystem.Models
{
    public class ProfitSummaryViewModel
    {
        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        public List<CustomerProfit> CustomerProfits { get; set; } = new();

        public class CustomerProfit
        {
            public string CustomerName { get; set; }
            public decimal TotalProfit { get; set; }
            public string ProductName { get; set; }
        }
    }
}
