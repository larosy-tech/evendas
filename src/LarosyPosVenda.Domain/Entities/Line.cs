using LarosyPosVenda.Domain.Exceptions;

namespace LarosyPosVenda.Domain.Entities;

public class Line
{
    public string CNPJ { get; set; }
    public int Id { get; set; }
    public string Name { get; set; }
}