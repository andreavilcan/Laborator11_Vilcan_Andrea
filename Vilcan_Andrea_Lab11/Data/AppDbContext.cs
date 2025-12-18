using Microsoft.EntityFrameworkCore;
using Vilcan_Andrea_Lab11.Models;

namespace Vilcan_Andrea_Lab11.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ShopList> ShopLists { get; set; } = null!;
}