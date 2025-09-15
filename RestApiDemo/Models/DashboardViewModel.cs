using RestApiDemo.Entities;

namespace RestApiDemo.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TodaySalesTotal { get; set; }
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public IEnumerable<Sale> RecentSales { get; set; }
    }
}
