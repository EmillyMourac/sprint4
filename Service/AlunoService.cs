using biblioteca.DTOs;
using biblioteca.Model;
using Aluno.Repositories;

namespace AlunoApi.Services;

public class AlunoService
{
    private readonly AlunoRepository _repository;

    public AlunoService(AlunoRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AlunoRespostaDTOs>> ListarAtivosAsync()
    {
        var alunos = await _repository.ListarAtivosAsync();
        List<AlunoRespostaDTOs> resultado = new();

        foreach (var aluno in alunos)
        {
            resultado.Add(AlunoRespostaDTOs.DeAluno(aluno));
        }

        return resultado;
    }
}
