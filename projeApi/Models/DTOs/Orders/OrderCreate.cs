using System.ComponentModel.DataAnnotations;

namespace projeApi.Models.DTOs.Orders
{
    public class OrderCreate
    {
        public int ItemID { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Lütfen geçerli bir miktar girin.")]
        public int Quantity { get; set; }
    }
}
