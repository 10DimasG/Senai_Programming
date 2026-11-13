
using Microsoft.EntityFrameworkCore;

namespace ApiBanco
{
    public class ApiBancoContext : DbContext
    {
        public ApiBancoContext(
            DbContextOptions<ApiBancoContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}
