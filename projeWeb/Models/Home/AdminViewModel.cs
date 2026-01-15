
namespace projeWeb.Models.Home
{
    public class AdminViewModel
    {
        public int TotalProducts { get; set; }
        public int CriticalStock { get; set; }
        public int PendingOrders { get; set; }
        public int TotalPersonnel { get; set; }
        public List<int> OrderStatusCounts { get; internal set; }
        public List<string> CategoryLabels { get; internal set; }
        public List<int> CategoryCounts { get; internal set; }
        public List<string> OrderStatusLabels { get; internal set; }
    }
}


