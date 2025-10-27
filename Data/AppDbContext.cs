using Microsoft.EntityFrameworkCore;
using ProducaoApi.Models;

namespace ProducaoApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Esta linha cria a "ponte" entre nosso modelo C# e a tabela no banco de dados.
    public DbSet<LeituraTemperatura> LeiturasTemperatura { get; set; }
}