using Microsoft.EntityFrameworkCore;
using SqliteApi.Models; // <- correct namespace for User model

namespace SqliteApi.Data       // <- correct namespace, exactly Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
    }
}
