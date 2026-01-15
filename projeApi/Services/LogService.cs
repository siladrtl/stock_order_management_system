using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using projeApi.Models;
using projeApi.Models.DTOs;
using System.Security.Claims;
using System.Text.Json;

namespace projeApi.Services
{
    public class LogService : ILogService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogService(IHttpContextAccessor accessor)
        {
            _httpContextAccessor = accessor;
        }

        public List<LogEntryTemp> CreateLogEntries(ChangeTracker tracker)
        {
            var currentUser = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value
                            ?? "system@localhost";

            var currentTime = DateTime.Now;
            var logs = new List<LogEntryTemp>();

            var entries = tracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted)
                .ToList();

            foreach (var entry in entries)
            {
                var log = new LogEntry
                {
                    TableName = entry.Entity.GetType().Name,
                    Operation = entry.State.ToString(),
                    PerformedBy = currentUser,
                    PerformedAt = currentTime,
                   // primary key alani bos 
                };

                if (entry.State == EntityState.Modified)
                {
                    var oldValues = new Dictionary<string, object?>();
                    var newValues = new Dictionary<string, object?>();

                    foreach (var prop in entry.Properties)
                    {
                        if (prop.IsModified && prop.Metadata.Name != "ModifiedBy" && prop.Metadata.Name != "ModifiedDate")
                        {
                            oldValues[prop.Metadata.Name] = prop.OriginalValue;
                            newValues[prop.Metadata.Name] = prop.CurrentValue;
                        }
                    }

                    if (oldValues.Count == 0 && newValues.Count == 0)
                        continue;

                    log.OldValues = JsonSerializer.Serialize(oldValues);
                    log.NewValues = JsonSerializer.Serialize(newValues);
                }
                else if (entry.State == EntityState.Added)
                {
                    var newValues = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue);
                    log.NewValues = JsonSerializer.Serialize(newValues);
                }
                else if (entry.State == EntityState.Deleted)
                {
                    var oldValues = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue);
                    log.OldValues = JsonSerializer.Serialize(oldValues);
                }

                logs.Add(new LogEntryTemp
                {
                    Log = log,
                    Entry = entry
                });
            }

            return logs;
        }
    }

}

