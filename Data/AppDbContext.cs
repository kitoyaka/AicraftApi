
using Microsoft.EntityFrameworkCore;
using AircraftApi.Models;

namespace AircraftApi.Data

{
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<AircraftSpec> AircraftSpecs { get; set; }
}

}
  