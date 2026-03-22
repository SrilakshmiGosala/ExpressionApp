using Microsoft.EntityFrameworkCore;
using ExpressionApp.Models;

namespace ExpressionApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ExpressionResult> Results { get; set; }
    }
}