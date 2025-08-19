using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using munchApi.Models;


namespace munchApi.Context
{
    public class MunchContext : DbContext
    {
    public MunchContext(DbContextOptions<MunchContext> options) : base(options)
    {
    }

    public DbSet<Profile> Profiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Profile>()
            .Property(p => p.Id)
            .ValueGeneratedOnAdd();

        base.OnModelCreating(modelBuilder);
    }
}

}
