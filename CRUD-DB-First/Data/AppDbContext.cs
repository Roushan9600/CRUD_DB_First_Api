using CRUD_DB_First.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_DB_First.Data {
    public class AppDbContext : DbContext {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> Users { get; set; }

    }
}
