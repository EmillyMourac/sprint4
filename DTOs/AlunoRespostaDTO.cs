using biblioteca.Model;

namespace biblioteca.DTOs;

public class AlunoRespostaDTOs
{
    public int IdAluno { get; private set; }
    public string Matricula { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public string? Telefone { get; private set; }
    public DateOnly? DataNascimento { get; private set; }

    public AlunoRespostaDTOs(
        int idAluno,
        string matricula,
        string nome,
        string email,
        string? telefone,
        DateOnly? dataNascimento)
    {
        IdAluno = idAluno;
        Matricula = matricula;
        Nome = nome;
        Email = email;
        Telefone = telefone;
        DataNascimento = dataNascimento;
    }

    public static AlunoRespostaDTOs DeAluno(biblioteca.Model.Aluno aluno)
    {
        return new AlunoRespostaDTOs(
            aluno.idAluno,
            aluno.Matricula,
            aluno.Nome,
            aluno.Email,
            aluno.Telefone,
            aluno.DataNascimento);
    }
}