using Microsoft.EntityFrameworkCore;
using TickerQ.EntityFrameworkCore.Configurations;
using TickerQImplement.Entities;

namespace TickerQImplement.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):
        base(options)
    {
    }
    
    public virtual DbSet<User> Users { get; set; }
    public virtual DbSet<Stock> Stocks { get; set; }
    public virtual DbSet<UserStock> UserStocks { get; set; }
    
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        
        //Relations setup
        
        builder.Entity<UserStock>()
            .HasOne(us => us.User)
            .WithMany(u => u.UserStocks)
            .HasForeignKey(us => us.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<UserStock>()
            .HasOne(us => us.Stock)
            .WithMany(s => s.UserStocks)
            .HasForeignKey(us => us.StockId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Entity<Stock>(entity =>
        {
            entity.HasIndex(s => s.StockIdentifierNumber)
                .IsUnique();
            
            entity.Property(s => s.StockUrl)
                .HasComputedColumnSql(
                    "'https://nepalstock.com.np/company/detail/' || \"StockIdentifierNumber\"::text",
                    stored: true);
        });
        
        // Stock seed data
        builder.Entity<Stock>().HasData(
            new Stock { Id = 1, Name = "AHPC", StockIdentifierNumber = 360 },
            new Stock { Id = 2, Name = "JBBL", StockIdentifierNumber = 418 },
            new Stock { Id = 3, Name = "HDHPC", StockIdentifierNumber = 2880 },
            new Stock { Id = 4, Name = "NRIC", StockIdentifierNumber = 2881 },
            new Stock { Id = 5, Name = "NLIC", StockIdentifierNumber = 187 },
            new Stock { Id = 6, Name = "SMB", StockIdentifierNumber = 2771 },
            new Stock { Id = 7, Name = "KBL", StockIdentifierNumber = 142 },
            new Stock { Id = 8, Name = "NMB", StockIdentifierNumber = 238 },
            new Stock { Id = 9, Name = "UPPER", StockIdentifierNumber = 2792 }
        );

        // User seed data
        builder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Name = "Sarovar Bhandari",
                Email = "sarovarbhandari@518.com",
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            }
        );
        
        
        // Apply TickerQ entity configurations explicitly
        builder.ApplyConfiguration(new TimeTickerConfigurations());
        builder.ApplyConfiguration(new CronTickerConfigurations());
        builder.ApplyConfiguration(new CronTickerOccurrenceConfigurations());

        // Alternatively, apply all configurations from assembly:
        // builder.ApplyConfigurationsFromAssembly(typeof(TimeTickerConfigurations).Assembly);
    }
}