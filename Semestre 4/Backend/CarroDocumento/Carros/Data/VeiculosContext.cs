using Microsoft.EntityFrameworkCore;

public class VeiculosContext(DbContextOptions<VeiculosContext> options) : DbContext(options)
{
    public DbSet<Veiculos.Models.Carro> Carros { get; set; } = default!;
    public DbSet<Veiculos.Models.Documento> Documentos { get; set; } = default!;
    public DbSet<Veiculos.Models.Naruto> Naruto { get; set; } = default!;
}                                                                       
