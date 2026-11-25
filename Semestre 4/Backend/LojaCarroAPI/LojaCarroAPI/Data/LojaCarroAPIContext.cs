using Microsoft.EntityFrameworkCore;

public class LojaCarroAPIContext(DbContextOptions<LojaCarroAPIContext> options) : DbContext(options)
{
    public DbSet<LojaCarroAPI.carro> carro { get; set; } = default!;
    public DbSet<LojaCarroAPI.cliente> cliente { get; set; } = default!;
}
