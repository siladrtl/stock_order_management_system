namespace projeApi.Models.DTOs.Orders
{
    public class OrderList
    {
        public int OrderID { get; set; }
        public string DocumentNo { get; set; } = "";
        public string RequestedByEmail { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public DateTime CreatedDate { get; set; }

       //ozet bilgileri
        public int LineCount { get; set; }
        public int TotalQuantity { get; set; }
    }
}
