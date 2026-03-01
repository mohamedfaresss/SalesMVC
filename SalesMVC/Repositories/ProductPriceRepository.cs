using Dapper;
using SalesMVC.Data;
using SalesMVC.Models;

namespace SalesMVC.Repositories;

public class ProductPriceRepository
{
    private readonly DapperContext _context;

    public ProductPriceRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductPriceVM>> GetAll()
    {
        using var db = _context.CreateConnection();

        var sql = @"
        SELECT 
            pp.PriceId,
            p.ProductName,
            ct.TypeName,
            pp.Price
        FROM ProductPrices pp
        JOIN Products p
            ON p.ProductId = pp.ProductId
        JOIN CustomerTypes ct
            ON ct.CustomerTypeId = pp.CustomerTypeId";

        return await db.QueryAsync<ProductPriceVM>(sql);
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        using var db = _context.CreateConnection();
        return await db.QueryAsync<Product>(
            "SELECT * FROM Products");
    }

    public async Task<IEnumerable<PriceType>> GetTypes()
    {
        using var db = _context.CreateConnection();
        return await db.QueryAsync<PriceType>(
            "SELECT * FROM CustomerTypes");
    }

    public async Task Add(ProductPrice price)
    {
        using var db = _context.CreateConnection();

        var sql = @"
        INSERT INTO ProductPrices
        (ProductId, CustomerTypeId, Price)
        VALUES
        (@ProductId,@CustomerTypeId,@Price)";

        await db.ExecuteAsync(sql, price);
    }

    public async Task<ProductPrice> GetById(int id)
    {
        using var db = _context.CreateConnection();

        return await db.QueryFirstOrDefaultAsync<ProductPrice>(
            "SELECT * FROM ProductPrices WHERE PriceId=@id",
            new { id });
    }

    public async Task Update(ProductPrice price)
    {
        using var db = _context.CreateConnection();

        var sql = @"
        UPDATE ProductPrices
        SET ProductId=@ProductId,
            CustomerTypeId=@CustomerTypeId,
            Price=@Price
        WHERE PriceId=@PriceId";

        await db.ExecuteAsync(sql, price);
    }

    public async Task Delete(int id)
    {
        using var db = _context.CreateConnection();

        await db.ExecuteAsync(
            "DELETE FROM ProductPrices WHERE PriceId=@id",
            new { id });
    }
}