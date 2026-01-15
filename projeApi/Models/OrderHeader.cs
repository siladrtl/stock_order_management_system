using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projeApi.Models
{
    public class OrderHeader
    {
        [Key]
        public int OrderID { get; set; }

        [Required]
        [MaxLength(50)]
        public string DocumentNo { get; set; } = string.Empty;

        [Required]
        public int RequestedByUserID { get; set; }

        [ForeignKey(nameof(RequestedByUserID))]
        public User? RequestedBy { get; set; }  //navigasyon iliskisi 

        [MaxLength(20)]
        public string Status { get; set; } = "Pending";

        [MaxLength(100)]
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public ICollection<OrderDetail>? OrderDetails { get; set; } // 1-N iliski
    }
}
