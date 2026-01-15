using System.ComponentModel.DataAnnotations;

namespace projeWeb.Models.Order
{
    public class OrderCreateViewModel
    {
        public int ItemID { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int AvailableStock { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir miktar girin.")]
        public int Quantity { get; set; }
    }
}
