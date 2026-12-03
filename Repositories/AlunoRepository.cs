using biblioteca.Data;
using biblioteca.Model;
using Npgsql;

namespace Aluno.Repositories;

public class AlunoRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public AlunoRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<biblioteca.Model.Aluno>> ListarAtivosAsync()
    {
        List<biblioteca.Model.Aluno> alunos = new();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT id_aluno, matricula, nome, email, telefone, data_nascimento
            FROM aluno;
            """;

        await using NpgsqlCommand comando = new(sql, conexao);
        await using NpgsqlDataReader leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            int idAluno = leitor.GetInt32(0);
            string matricula = leitor.GetString(1);
            string nome = leitor.GetString(2);
            string email = leitor.GetString(3);
            string? telefone = leitor.IsDBNull(4) ? null : leitor.GetString(4);
            DateOnly? dataNascimento = leitor.IsDBNull(5)
                ? null
                : DateOnly.FromDateTime(leitor.GetDateTime(5));

            alunos.Add(new biblioteca.Model.Aluno(
                idAluno,
                nome,
                matricula,
                email,
                telefone,
                dataNascimento));
        }

        return alunos;
    }
}
