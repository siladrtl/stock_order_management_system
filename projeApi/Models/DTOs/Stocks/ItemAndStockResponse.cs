namespace projeApi.Models.DTOs.Stocks
{
    public class ItemAndStockResponse
    {
        public int ItemID { get; set; }
        public int StockID { get; set; }

        public string ItemName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Category { get; set; }

        public int Quantity { get; set; }
        public int MinValue { get; set; }
    }
}
