using Microsoft.EntityFrameworkCore;
using RateIt.Models.Entities;

namespace RateIt.Models.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Film> Films { get; set; }
    public DbSet<Review> Reviews { get; set; }

}