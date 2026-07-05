using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    // DbSets represent the collections of your entities that map to tables
    public DbSet<Platform> Platforms { get; set; }
    public DbSet<Well> Wells { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            /// Creates a local lightweight database file named 'syncdata.db' in your directory
            optionsBuilder.UseSqlite(@"Data Source=syncdata.db;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Explicitly defining the One-to-Many relationship fluent configuration
        modelBuilder.Entity<Well>()
            .HasOne(w => w.Platform)
            .WithMany(p => p.Wells)
            .HasForeignKey(w => w.PlatformId)
            .OnDelete(DeleteBehavior.Cascade); // Deleting a platform will delete its wells
    }
}