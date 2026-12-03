using biblioteca.DTOs;
using LivroApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LivroApi.Controllers;

[ApiController]
[Route("api/livros")]
public class LivrosController : ControllerBase
{
    private readonly LivroService _service;

    public LivrosController(LivroService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<LivroRespostaDTOs>>> Listar()
    {
        return Ok(await _service.ListarAtivosAsync());
    }
}