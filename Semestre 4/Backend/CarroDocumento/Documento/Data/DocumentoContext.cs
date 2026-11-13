using Microsoft.EntityFrameworkCore;

public class DocumentoContext(DbContextOptions<DocumentoContext> options) : DbContext(options)
{
    public DbSet<Documento.Models.documento> documentos { get; set; } = default!;
}
