using System.ComponentModel.DataAnnotations;

namespace projeWeb.Models.Stock
{
    public class StockUpdateViewModel
    {
        [Required]
        public int ItemID { get; set; }

        [Required]
        public int StockID { get; set; }

        [Required, MaxLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [Required]
        public int Quantity { get; set; }

        [Required]
        public int MinValue { get; set; }
    }
}
