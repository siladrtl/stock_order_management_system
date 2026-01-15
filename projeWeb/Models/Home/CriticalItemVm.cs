namespace projeWeb.Models.Home
{
    public class CriticalItemVm
    {
        public int ItemID { get; set; }
        public string ItemName { get; set; } = "";
        public string Category { get; set; } = "";
        public int Quantity { get; set; }
        public int MinValue { get; set; }
    }
}
