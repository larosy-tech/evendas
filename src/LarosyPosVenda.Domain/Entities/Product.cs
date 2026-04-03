using LarosyPosVenda.Domain.Exceptions;

namespace LarosyPosVenda.Domain.Entities;



public class Product
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Details { get; set; }
    public double Weight { get; set; }
    public double Price { get; set; }
    public double CostPrice { get; set; }
    public double BuyPrice { get; set; }
    public string Unit { get; set; }
    public bool Disabled { get; set; }
    public int Gender { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsWebStore { get; set; }
    public string Grid { get; set; }
    public string Barcode { get; set; }
    public string GridTable { get; set; }
    public string Cloth1 { get; set; }
    public string Cloth2 { get; set; }
    public DateTime LastBalanceAt { get; set; }
    public DateTime LastPurchaseAt { get; set; }
    public string In { get; set; }
    public string Out { get; set; }
    public string Supplier { get; set; }
    public string InitialId { get; set; }
    public DateTime LastSupplierPurchase { get; set; }
    public double EmployeePrice { get; set; }
    public int NCM { get; set; }
    public int MaximumStock { get; set; }
    public int MinimumStock { get; set; }
    public int ICP { get; set; }
    public int MixId { get; set; }
    public int CEST { get; set; }
    public bool WebUpdate { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
    public int GroupId { get; set; }
    public string GroupName { get; set; }
    public int CollectionId { get; set; }
    public string CollectionName { get; set; }
    public int LineId { get; set; }
    public string LineName { get; set; }
    public int ColorId { get; set; }
    public string ColorName { get; set; }
    public int SizeId { get; set; }
    public string SizeName { get; set; }
    public int Quantity { get; set; }
    public int StoreId { get; set; }
    public int ElementNumber { get; set; }
    public string Sku { get; set; }
    public int SkuQuantity { get; set; }
    public string Size { get; set; }
    public Category Category { get; set; }
    public Group Group { get; set; }
    public Collection Collection { get; set; }
    public Line Line { get; set; }
    public List<Color> Colors { get; set; }
}
