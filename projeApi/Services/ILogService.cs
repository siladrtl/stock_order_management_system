using Microsoft.EntityFrameworkCore.ChangeTracking;
using projeApi.Models.DTOs;
using System.Collections.Generic;

namespace projeApi.Services
{
    public interface ILogService
    {
        List<LogEntryTemp> CreateLogEntries(ChangeTracker changeTracker);
    }

}