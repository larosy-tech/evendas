namespace LarosyPosVenda.Domain.Exceptions;

/// <summary>
/// Lançada quando um recurso solicitado não é encontrado.
/// Mapeia para HTTP 404.
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string resourceName, object key)
        : base($"'{resourceName}' com identificador '{key}' não foi encontrado.", statusCode: 404)
    {
    }

    public NotFoundException(string message)
        : base(message, statusCode: 404)
    {
    }
}