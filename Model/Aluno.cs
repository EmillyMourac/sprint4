using System.ComponentModel.DataAnnotations;

namespace biblioteca.Model;

public class Aluno
{
    private int _idAluno;
    private string _nome = string.Empty;
    private string _matricula = string.Empty;
    private string _email = string.Empty;
    private string? _telefone;
    private DateOnly? _dataNascimento;

    public int idAluno
    {
        get => _idAluno;
        private set
        {
            if (value < 0)
                throw new ArgumentException("ID inválido.");

            _idAluno = value;
        }
    }

    public string Nome
    {
        get => _nome;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Nome obrigatório.");

            value = value.Trim();
            if (value.Length > 150)
                throw new ArgumentException("Nome deve possuir no máximo 150 caracteres.");

            _nome = value;
        }
    }

    public string Matricula
    {
        get => _matricula;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Matricula obrigatória.");

            value = value.Trim();
            if (value.Length > 20)
                throw new ArgumentException("Matricula deve possuir no máximo 20 caracteres.");

            _matricula = value;
        }
    }

    public string Email
    {
        get => _email;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("E-mail obrigatório.");

            value = value.Trim().ToLowerInvariant();
            if (value.Length > 150)
                throw new ArgumentException("E-mail deve possuir no máximo 150 caracteres.");

            if (!new EmailAddressAttribute().IsValid(value))
                throw new ArgumentException("E-mail inválido.");

            _email = value;
        }
    }

    public string? Telefone
    {
        get => _telefone;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                _telefone = null;
            else
            {
                value = value.Trim();
                if (value.Length > 20)
                    throw new ArgumentException("Telefone deve possuir no máximo 20 caracteres.");

                _telefone = value;
            }
        }
    }

    public DateOnly? DataNascimento
    {
        get => _dataNascimento;
        private set
        {
            if (value > DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Data de nascimento não pode ser futura.");

            _dataNascimento = value;
        }
    }

    public Aluno(
        int idAluno,
        string nome,
        string matricula,
        string email,
        string? telefone,
        DateOnly? dataNascimento)
    {
        this.idAluno = idAluno;
        Nome = nome;
        Matricula = matricula;
        Email = email;
        Telefone = telefone;
        DataNascimento = dataNascimento;
    }

    public Aluno(
        string nome,
        string matricula,
        string email,
        string? telefone,
        DateOnly? dataNascimento)
        : this(0, nome, matricula, email, telefone, dataNascimento)
    {
    }
}