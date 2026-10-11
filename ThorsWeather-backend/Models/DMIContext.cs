using Microsoft.EntityFrameworkCore;
using ThorsWeather.Models.Domain;

namespace ThorsWeather.Models;

public class DMIContext : DbContext
{
    public DMIContext(DbContextOptions<DMIContext> options)
        : base(options)
    {
    }

    // vi sætter databasen op her, med DbSet
    public DbSet<DMIObservationProperty> ObservationProperties { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Id er primary key
        modelBuilder.Entity<DMIObservationProperty>().HasKey(t => t.Id);
    }
}