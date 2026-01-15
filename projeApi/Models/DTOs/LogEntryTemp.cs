using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace projeApi.Models.DTOs
{
    public class LogEntryTemp
    {
        public LogEntry Log { get; set; } = new();
        public EntityEntry Entry { get; set; } = default!;
    }
}



   