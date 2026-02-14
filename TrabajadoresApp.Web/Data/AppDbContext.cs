using Microsoft.EntityFrameworkCore;
using TrabajadoresApp.Web.Models;

namespace TrabajadoresApp.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Trabajador> Trabajadores { get; set; }
    }
}
