namespace ListagemClientes.Api.Models.DTOs;

public class ClienteResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = null!;
    public string Email { get; set; } = null!;
}
