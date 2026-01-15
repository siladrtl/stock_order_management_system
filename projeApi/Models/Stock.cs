using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace projeApi.Models
{
    public class Stock
    {
        [Key]
        public int StockID { get; set; }                    

        // FK -> Item
        [Required]
        public int ItemID { get; set; }
        public Item? Item { get; set; }              //navigation        

        [Required]
        public int Quantity { get; set; }                    

        [Required]
        public int MinValue { get; set; }                   

        [MaxLength(100)]
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [MaxLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }
    }
}

