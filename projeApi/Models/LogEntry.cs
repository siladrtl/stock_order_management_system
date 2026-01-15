using System.ComponentModel.DataAnnotations;

namespace projeApi.Models
{
    public class LogEntry
    {
        [Key]
        public int LogEntryID { get; set; }

        public string TableName { get; set; } = "";
        public string Operation { get; set; } = ""; // Added / Modified / Deleted
        public string PrimaryKey { get; set; } = "";

        public string PerformedBy { get; set; } = "system@localhost";
        public DateTime PerformedAt { get; set; } = DateTime.Now;

        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
    }
}

