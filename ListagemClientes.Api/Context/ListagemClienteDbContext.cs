using ListagemClientes.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ListagemClientes.Api.Context;

public class ListagemClienteDbContext(DbContextOptions<ListagemClienteDbContext> opt) : DbContext(opt)
{
    public DbSet<Clientes> Clientes => Set<Clientes>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(GetType().Assembly);
    }

}
