using Microsoft.EntityFrameworkCore;
using TaxiAdmin.Application.Interfaces;
using TaxiAdmin.Domain.Entities;

namespace TaxiAdmin.Infrastructure.Persistence;

public class TaxiAdminDbContext : DbContext, IUnitOfWork
{
    public TaxiAdminDbContext(DbContextOptions<TaxiAdminDbContext> options) : base(options)
    {
    }

    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Taxi> Taxis => Set<Taxi>();
    public DbSet<Trip> Trips => Set<Trip>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaxiAdminDbContext).Assembly);
    }
}
