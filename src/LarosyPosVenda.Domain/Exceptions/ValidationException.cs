namespace LarosyPosVenda.Domain.Exceptions;

/// <summary>
/// Lançada quando uma ou mais regras de validação são violadas.
/// Mapeia para HTTP 400.
/// </summary>
public class ValidationException : DomainException
{
    public IReadOnlyList<string> Errors { get; }

    // Aceita múltiplos erros de validação de uma vez
    public ValidationException(IEnumerable<string> errors)
        : base("Um ou mais erros de validação ocorreram.", statusCode: 400)
    {
        Errors = errors.ToList().AsReadOnly();
    }

    public ValidationException(string error)
        : base(error, statusCode: 400)
    {
        Errors = new List<string> { error }.AsReadOnly();
    }
}   