using biblioteca.Model;

namespace biblioteca.DTOs;

public class LivroRespostaDTOs
{
    public int IdLivro { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public string Editora { get; private set; }
    public int? AnoPublicacao { get; private set; }
    public string? ISBN { get; private set; }
    public int QuantidadeTotal { get; private set; }
    public int QuantidadeDisponivel { get; private set; }

    public LivroRespostaDTOs(
        int idLivro,
        string titulo,
        string autor,
        string editora,
        int? anoPublicacao,
        string? isbn,
        int quantidadeTotal,
        int quantidadeDisponivel)
    {
        IdLivro = idLivro;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        AnoPublicacao = anoPublicacao;
        ISBN = isbn;
        QuantidadeTotal = quantidadeTotal;
        QuantidadeDisponivel = quantidadeDisponivel;
    }

    public static LivroRespostaDTOs DeLivro(biblioteca.Model.Livro livro)
    {
        return new LivroRespostaDTOs(
            livro.idLivro,
            livro.Titulo,
            livro.Autor,
            livro.Editora,
            livro.AnoPublicacao,
            livro.ISBN,
            livro.QuantidadeTotal,
            livro.QuantidadeDisponivel);
    }
}