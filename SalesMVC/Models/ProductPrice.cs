namespace SalesMVC.Models;

public class ProductPrice
{
    public int PriceId { get; set; }

    public int ProductId { get; set; }

    public int CustomerTypeId { get; set; }

    public decimal Price { get; set; }
}