namespace projeApi.Models.DTOs.Orders
{
    public class OrderDetailDTO
    {
        public int OrderID { get; set; }
        public string DocumentNo { get; set; } = "";
        public string RequestedByEmail { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public DateTime CreatedDate { get; set; }
        public string? ModifiedByEmail { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public List<Line> Lines { get; set; } = new();

        public class Line
        {
            public int OrderDetailID { get; set; }
            public int ItemID { get; set; }
            public string ItemName { get; set; } = "";
            public int Quantity { get; set; }
        }
    }
}
