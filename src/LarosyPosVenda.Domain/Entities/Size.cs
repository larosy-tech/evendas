using LarosyPosVenda.Domain.Exceptions;

namespace LarosyPosVenda.Domain.Entities;

public class Size
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
    public int StoreId { get; set; }
    public string Sku { get; set; }
}

