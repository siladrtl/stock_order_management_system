using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using projeApi.Models;
using projeApi.Services;
using System.Text.Json;

namespace projeApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public override int SaveChanges()
        {
            var logService = this.GetService<ILogService>();
            var tempLogs = logService?.CreateLogEntries(ChangeTracker);

            var result = base.SaveChanges(); // ID'ler burada kesinlesir

            if (tempLogs != null && tempLogs.Any())
            {
                foreach (var temp in tempLogs)
                {
                    var keyProp = temp.Entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                    var realId = keyProp?.CurrentValue?.ToString() ?? "Unknown";
                    temp.Log.PrimaryKey = realId;

                    // newvalues'daki tum ıd alanlarini guncelle
                    if (temp.Log.Operation == "Added" && !string.IsNullOrEmpty(temp.Log.NewValues))
                    {
                        var newValDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(temp.Log.NewValues);
                        if (newValDict != null)
                        {
                            foreach (var prop in temp.Entry.Properties)
                            {
                                if (newValDict.ContainsKey(prop.Metadata.Name))
                                {
                                    newValDict[prop.Metadata.Name] = prop.CurrentValue;
                                }
                            }

                            temp.Log.NewValues = JsonSerializer.Serialize(newValDict);
                        }
                    }
                }

                this.LogEntries.AddRange(tempLogs.Select(t => t.Log));
                base.SaveChanges(); // loglari ayrı kaydet 
            }

            return result;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var logService = this.GetService<ILogService>();
            var tempLogs = logService?.CreateLogEntries(ChangeTracker);

            var result = await base.SaveChangesAsync(cancellationToken); // ID'ler burada netlesir

            if (tempLogs != null && tempLogs.Any())
            {
                foreach (var temp in tempLogs)
                {
                    var keyProp = temp.Entry.Properties.FirstOrDefault(p => p.Metadata.IsPrimaryKey());
                    var realId = keyProp?.CurrentValue?.ToString() ?? "Unknown";
                    temp.Log.PrimaryKey = realId;

                    // tum ıd degerlerini duzelt 
                    if (temp.Log.Operation == "Added" && !string.IsNullOrEmpty(temp.Log.NewValues))
                    {
                        var newValDict = JsonSerializer.Deserialize<Dictionary<string, object?>>(temp.Log.NewValues);
                        if (newValDict != null)
                        {
                            foreach (var prop in temp.Entry.Properties)
                            {
                                if (newValDict.ContainsKey(prop.Metadata.Name))
                                {
                                    newValDict[prop.Metadata.Name] = prop.CurrentValue;
                                }
                            }

                            temp.Log.NewValues = JsonSerializer.Serialize(newValDict);
                        }
                    }
                }

                await this.LogEntries.AddRangeAsync(tempLogs.Select(t => t.Log), cancellationToken);
                await base.SaveChangesAsync(cancellationToken);
            }

            return result;
        }

        // DbSet
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<OrderHeader> OrderHeader { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }
        public DbSet<LogEntry> LogEntries { get; set; }

        // Model olusturma (iliski ve constraint tanimlari)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>(e =>
            {
                e.ToTable("Roles");
                e.HasIndex(r => r.RoleName).IsUnique();
            });

            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("Users");
                e.HasIndex(u => u.Email).IsUnique();
                e.HasOne(u => u.Role)
                    .WithMany(r => r.Users)
                    .HasForeignKey(u => u.RoleID)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Item>()
                .HasOne(i => i.Stock)
                .WithOne(s => s.Item)
                .HasForeignKey<Stock>(s => s.ItemID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Item>().HasIndex(i => i.ItemName);
            modelBuilder.Entity<Item>().HasIndex(i => i.Category);

            modelBuilder.Entity<OrderHeader>(e =>
            {
                e.ToTable("OrderHeader");
                e.HasOne(o => o.RequestedBy)
                    .WithMany(u => u.RequestedOrders)
                    .HasForeignKey(o => o.RequestedByUserID)
                    .OnDelete(DeleteBehavior.Restrict);
                e.Property(o => o.Status).HasDefaultValue("Pending");
                e.HasIndex(o => o.DocumentNo).IsUnique();
            });

            modelBuilder.Entity<OrderDetail>(e =>
            {
                e.ToTable("OrderDetail");
                e.HasOne(d => d.OrderHeader)
                    .WithMany(h => h.OrderDetails)
                    .HasForeignKey(d => d.OrderID)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(d => d.Item)
                    .WithMany()
                    .HasForeignKey(d => d.ItemID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
