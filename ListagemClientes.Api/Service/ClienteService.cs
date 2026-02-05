using ListagemClientes.Api.Context;
using ListagemClientes.Api.Models;
using ListagemClientes.Api.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ListagemClientes.Api.Service;

public class ClienteService
{
    private readonly ListagemClienteDbContext _context;

    public ClienteService(ListagemClienteDbContext context)
    {
        _context = context;
    }

    public async Task<List<ClienteResponse>> ListarAsync()
    {
        return await _context.Clientes
            .Select(c => new ClienteResponse
            {
                Id = c.Id,
                Nome = c.Nome,
                Email = c.Email
            }).ToListAsync();
    }

    public async Task<ClienteResponse> CriarAsync(CreateClienteRequest request)
    {
        var emailJaExiste = await _context.Clientes
            .AnyAsync(c => c.Email == request.Email);

        if (emailJaExiste)
            throw new InvalidOperationException("Já existe um cliente com este email.");

        var cliente = new Clientes
        {
            Nome = request.Nome,
            Email = request.Email
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return new ClienteResponse
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Email = cliente.Email
        };
    }
}
