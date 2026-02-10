using Microsoft.EntityFrameworkCore;
using Tarea2Api.Models;

namespace Tarea2Api.Data
{
   
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}