namespace projeApi.Models.DTOs.Home
{
    public class AdminDashboard
    {
        public int TotalProducts { get; set; }
        public int CriticalStock { get; set; }
        public int PendingOrders { get; set; }
        public int TotalPersonnel { get; set; }
    }
}
