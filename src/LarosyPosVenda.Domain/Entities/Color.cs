using LarosyPosVenda.Domain.Exceptions;

namespace LarosyPosVenda.Domain.Entities;
public class Color
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Size> Sizes { get; set; }
}