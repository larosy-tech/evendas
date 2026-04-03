using LarosyPosVenda.Domain.Exceptions;

namespace LarosyPosVenda.Domain.Entities;

public class Collection
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string CreatedAt { get; set; }
    public string ExpirationAt { get; set; }
}