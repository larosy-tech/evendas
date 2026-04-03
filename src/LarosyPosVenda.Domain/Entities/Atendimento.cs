using LarosyPosVenda.Domain.Exceptions;

namespace LarosyPosVenda.Domain.Entities;

public class Atendimento
{
    public int Id { get; private set; }
    public string ClienteNome { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public string Status { get; private set; } = "Aberto";
    public DateTime DataAbertura { get; private set; } = DateTime.UtcNow;
    public DateTime? DataEncerramento { get; private set; }

    protected Atendimento() { }

    public static Atendimento Criar(string clienteNome, string descricao, string status)
    {
        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(clienteNome))
            erros.Add("O nome do cliente é obrigatório.");

        if (string.IsNullOrWhiteSpace(descricao))
            erros.Add("A descrição é obrigatória.");

        if (erros.Count > 0)
            throw new ValidationException(erros);

        return new Atendimento
        {
            ClienteNome = clienteNome,
            Descricao = descricao,
            Status = status
        };
    }

    public static Atendimento CriarSeed(int id, string clienteNome, string descricao, string status)
    {
        var atendimento = Criar(clienteNome, descricao, status);
        atendimento.Id = id;
        return atendimento;
    }

    public void Atualizar(string clienteNome, string descricao, string status)
    {
        if (Status == "Encerrado")
            throw new BusinessRuleException(
                ruleName: "AtendimentoEncerradoImutavel",
                message: "Não é possível alterar um atendimento já encerrado."
            );

        var erros = new List<string>();

        if (string.IsNullOrWhiteSpace(clienteNome))
            erros.Add("O nome do cliente é obrigatório.");

        if (string.IsNullOrWhiteSpace(descricao))
            erros.Add("A descrição é obrigatória.");

        if (erros.Count > 0)
            throw new ValidationException(erros);

        ClienteNome = clienteNome;
        Descricao = descricao;
        Status = status;

        if (status == "Encerrado")
            DataEncerramento = DateTime.UtcNow;
    }
}