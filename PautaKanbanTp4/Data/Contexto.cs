using Microsoft.EntityFrameworkCore;
using PautaKanbanTp4.Model;

namespace PautaKanbanTp4.Data;

public class Contexto : DbContext
{
    public Contexto(DbContextOptions<Contexto> options) : base(options) { }

    public DbSet<Tarefa> Tarefas { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tarefa>().Property(t => t.Etapa).HasConversion<string>();
        modelBuilder.Entity<Tarefa>().Property(t => t.Prioridade).HasConversion<string>();
    }
}