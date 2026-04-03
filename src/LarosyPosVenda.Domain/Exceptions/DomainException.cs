namespace LarosyPosVenda.Domain.Exceptions;

/// <summary>
/// Exceção base para todas as exceções de domínio da aplicação.
/// Nunca lance essa classe diretamente — prefira os tipos específicos abaixo.
/// </summary>
public abstract class DomainException : Exception
{
    public int StatusCode { get; }

    protected DomainException(string message, int statusCode = 400)
        : base(message)
    {
        StatusCode = statusCode;
    }

    protected DomainException(string message, Exception innerException, int statusCode = 400)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }
}