using Microsoft.EntityFrameworkCore;
using myclawcode.Models;

namespace myclawcode.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
}
