namespace SalesMVC.Models;

public class ProductPriceVM
{
    public int PriceId { get; set; }

    public string ProductName { get; set; }

    public string TypeName { get; set; }

    public decimal Price { get; set; }
}