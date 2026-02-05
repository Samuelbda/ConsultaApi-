using Consulta_Aplicação.Application.DTOs;
using Consulta_Aplicação.Data.Repositories;
using Consulta_Aplicação.Domain.Entities;
using Consulta_Aplicação.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Consulta_Aplicação.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacientesController(IPacienteRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var pacientes = await repository.ObterTodosAsync();

        // Converte a Entity para DTO de saída
        var resultado = pacientes.Select(p => new PacienteOutputDto(p.Id, p.Nome));

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Post(PacienteInputDto input)
    {
        var novoPaciente = new Paciente
        {
            Nome = input.Nome,
            Cpf = input.Cpf
        };

        await repository.AdicionarAsync(novoPaciente);

        return Ok("Paciente cadastrado com sucesso!");
    }
}