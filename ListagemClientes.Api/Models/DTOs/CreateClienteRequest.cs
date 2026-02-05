namespace ListagemClientes.Api.Models.DTOs;

public class CreateClienteRequest
{
    public string Nome { get; set; } = null!;
    public string Email { get; set; } = null!;
}