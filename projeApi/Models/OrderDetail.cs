using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projeApi.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailID { get; set; }

        [Required]
        public int OrderID { get; set; }

        [ForeignKey(nameof(OrderID))]
        public OrderHeader? OrderHeader { get; set; }  // navigasyon ilişkisi

        [Required]
        public int ItemID { get; set; }

        [ForeignKey(nameof(ItemID))]
        public Item? Item { get; set; }  // navigasyon ilişkisi

        [Required]
        public int Quantity { get; set; }
    }
}
