namespace projeWeb.Models.Home
{
    public class HomeDashboardViewModel
    {
        public string Role { get; set; } = "";
        public string FullName { get; set; } = "";

        // Admin Sayacı
        public int TotalProducts { get; set; }
        public int CriticalStock { get; set; }
        public int PendingOrders { get; set; }
        public int TotalPersonnel { get; set; }

        // Personel Sayacı
        public int ProductCount { get; set; }
        public int MyOrders { get; set; }
        public int MyPendingOrders { get; set; }

        // Grafikler
        public List<string> MonthLabels { get; set; } = new();
        public List<int> OrdersPerMonth { get; set; } = new();

        public int CriticalCount { get; set; } // yarım daire
        public int NormalCount { get; set; }   // yarım daire

        public List<string> CategoryLabels { get; set; } = new(); // sütun grafik
        public List<int> CategoryCounts { get; set; } = new();    // sütun grafik

        public List<string> OrderStatusLabels { get; set; } = new();  // donut grafik
        public List<int> OrderStatusCounts { get; set; } = new();     // donut grafik

        // Ekstra: Kritik ürün listesi
        public List<CriticalItemVm> CriticalItems { get; set; } = new();

        // Son İşlemler
        public List<ActivityVm> RecentActivities { get; set; } = new();
    }
}
