// só para validar o e-mail verificando se segue o padrão exemplo@exemplo.com
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;

namespace biblioteca.Model;

public class Livro
{
    private int _idLivro;
    private string _titulo = string.Empty;
    private string _autor = string.Empty;
    private string _editora = string.Empty;

    public int idLivro
    {
        get => _idLivro;
        private set
        {
            if (value < 0)
                throw new ArgumentException("ID inválido.");
            _idLivro = value;
        }
    }

    public string Titulo
    {
        get => _titulo;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Titulo obrigatório.");

            value = value.Trim();
            if (value.Length > 200)
                throw new ArgumentException("Titulo deve possuir no máximo 200 caracteres.");

            _titulo = value;
        }
    }

    public string Autor
    {
        get => _autor;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Autor obrigatório.");

            value = value.Trim();
            if (value.Length > 150)
                throw new ArgumentException("Autor deve possuir no máximo 150 caracteres.");

            _autor = value;
        }
    }

    public string Editora
    {
        get => _editora;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Editora é obrigatória.");

            value = value.Trim();
            if (value.Length > 150)
                throw new ArgumentException("Editora deve possuir no máximo 150 caracteres.");

            _editora = value;
        }
    }

    public int? AnoPublicacao { get; private set; }
    public string? ISBN { get; private set; }
    public int QuantidadeTotal { get; private set; }
    public int QuantidadeDisponivel { get; private set; }

    public Livro(
        int idLivro,
        string titulo,
        string autor,
        string editora,
        int? anoPublicacao,
        string? isbn,
        int quantidadeTotal,
        int quantidadeDisponivel)
    {
        this.idLivro = idLivro;
        Titulo = titulo;
        Autor = autor;
        Editora = editora;
        AnoPublicacao = anoPublicacao;
        ISBN = isbn;
        QuantidadeTotal = quantidadeTotal;
        QuantidadeDisponivel = quantidadeDisponivel;
    }

    public Livro(
        string titulo,
        string autor,
        string editora,
        int? anoPublicacao,
        string? isbn,
        int quantidadeTotal,
        int quantidadeDisponivel)
        : this(0, titulo, autor, editora, anoPublicacao, isbn, quantidadeTotal, quantidadeDisponivel)
    {
    }
}