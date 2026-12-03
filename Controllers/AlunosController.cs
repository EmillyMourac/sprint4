using biblioteca.DTOs;
using AlunoApi.Services;
using Microsoft.AspNetCore.Mvc;
namespace AlunoApi.Controllers;

[ApiController]
[Route("api/alunos")]
public class alunosController : ControllerBase
{
    private readonly AlunoService _service;
    public alunosController(AlunoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<AlunoRespostaDTOs>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}