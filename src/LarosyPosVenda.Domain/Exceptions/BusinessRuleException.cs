namespace LarosyPosVenda.Domain.Exceptions;

/// <summary>
/// Lançada quando uma regra de negócio específica é violada.
/// Use quando a operação é válida em formato, mas inválida em contexto.
/// Mapeia para HTTP 422.
/// Exemplo: tentar reabrir um atendimento já encerrado.
/// </summary>
public class BusinessRuleException : DomainException
{
    public string RuleName { get; }

    public BusinessRuleException(string ruleName, string message)
        : base(message, statusCode: 422)
    {
        RuleName = ruleName;
    }
}