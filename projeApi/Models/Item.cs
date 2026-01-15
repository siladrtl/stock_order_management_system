using System.ComponentModel.DataAnnotations;

namespace projeApi.Models
{
    public class Item
    {
        [Key] 
        public int ItemID { get; set; }

        [Required, MaxLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [MaxLength(100)] 
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        //1 1 iliski
        public Stock? Stock { get; set; }
    }
}
