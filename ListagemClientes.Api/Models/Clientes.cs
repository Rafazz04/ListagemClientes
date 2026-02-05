using System.ComponentModel.DataAnnotations;

namespace ListagemClientes.Api.Models;

public class Clientes
{
    public int Id { get; set; }

    [Required]
    public string Nome { get; set; } = null!;

    [Required]
    public string Email { get; set; } = null!;
}
