using FluentValidation;
using ListagemClientes.Api.Models.DTOs;
using ListagemClientes.Api.Service;
using Microsoft.AspNetCore.Mvc;

namespace ListagemClientes.Api.Controllers;

[ApiController]
[Route("clientes")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _service;
    private readonly IValidator<CreateClienteRequest> _validator;

    public ClientesController(
        ClienteService service,
        IValidator<CreateClienteRequest> validator)
    {
        _service = service;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var clientes = await _service.ListarAsync();

        return Ok(clientes);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateClienteRequest request)
    {
        var validationResult = await _validator.ValidateAsync(request);

        if (!validationResult.IsValid)
            return BadRequest(validationResult.Errors);

        try
        {
            var cliente = await _service.CriarAsync(request);
            return CreatedAtAction(nameof(Get), new { id = cliente.Id }, cliente);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}