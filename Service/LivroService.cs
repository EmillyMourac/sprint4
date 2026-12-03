using biblioteca.DTOs;
using Livro.Repositories;

namespace LivroApi.Services;

public class LivroService
{
    private readonly LivroRepository _repository;

    public LivroService(LivroRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<LivroRespostaDTOs>> ListarAtivosAsync()
    {
        var livros = await _repository.ListarAtivosAsync();
        List<LivroRespostaDTOs> resultado = new();

        foreach (var livro in livros)
        {
            resultado.Add(LivroRespostaDTOs.DeLivro(livro));
        }

        return resultado;
    }
}