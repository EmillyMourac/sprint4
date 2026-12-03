using biblioteca.Data;
using biblioteca.Model;
using Npgsql;

namespace Livro.Repositories;

public class LivroRepository
{
    private readonly ConexaoBanco _conexaoBanco;

    public LivroRepository(ConexaoBanco conexaoBanco)
    {
        _conexaoBanco = conexaoBanco;
    }

    public async Task<List<biblioteca.Model.Livro>> ListarAtivosAsync()
    {
        List<biblioteca.Model.Livro> livros = new();

        await using NpgsqlConnection conexao =
            await _conexaoBanco.CriarConexaoAsync();

        const string sql = """
            SELECT id_livro, titulo, autor, editora, ano_publicacao,
                   isbn, quantidade_total, quantidade_disponivel
            FROM livro;
            """;

        await using NpgsqlCommand comando = new(sql, conexao);
        await using NpgsqlDataReader leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            int idLivro = leitor.GetInt32(0);
            string titulo = leitor.GetString(1);
            string autor = leitor.GetString(2);
            string editora = leitor.GetString(3);
            int? anoPublicacao = leitor.IsDBNull(4) ? null : leitor.GetInt32(4);
            string? isbn = leitor.IsDBNull(5) ? null : leitor.GetString(5);
            int quantidadeTotal = leitor.GetInt32(6);
            int quantidadeDisponivel = leitor.GetInt32(7);

            livros.Add(new biblioteca.Model.Livro(
                idLivro,
                titulo,
                autor,
                editora,
                anoPublicacao,
                isbn,
                quantidadeTotal,
                quantidadeDisponivel));
        }

        return livros;
    }
}
