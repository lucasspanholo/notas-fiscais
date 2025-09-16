using Microsoft.EntityFrameworkCore;
using ReadXML.Models;

namespace ReadXML.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<NotaFiscal> NotaFiscais { get; set; }
}