using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Data
{
    public class MyAppContext : DbContext
    {
        public MyAppContext(DbContextOptions<MyAppContext> options)
            : base(options)
        {
        }
        public DbSet<BudgetTracker.Models.Item> Items { get; set; } = null!;
    }
}
