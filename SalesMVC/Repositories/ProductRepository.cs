using Dapper;
using SalesMVC.Data;
using SalesMVC.Models;

namespace SalesMVC.Repositories;

public class ProductRepository
{
    private readonly DapperContext _context;

    public ProductRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Product>> GetAll()
    {
        using var db = _context.CreateConnection();
        return await db.QueryAsync<Product>(
            "SELECT * FROM Products");
    }

    public async Task<Product> GetById(int id)
    {
        using var db = _context.CreateConnection();
        return await db.QueryFirstOrDefaultAsync<Product>(
            "SELECT * FROM Products WHERE ProductId=@id",
            new { id });
    }

    public async Task Add(Product product)
    {
        using var db = _context.CreateConnection();

        await db.ExecuteAsync(
            "INSERT INTO Products(ProductName) VALUES(@ProductName)",
            product);
    }

    public async Task Update(Product product)
    {
        using var db = _context.CreateConnection();

        await db.ExecuteAsync(
            @"UPDATE Products 
              SET ProductName=@ProductName
              WHERE ProductId=@ProductId",
            product);
    }

    public async Task Delete(int id)
    {
        using var db = _context.CreateConnection();

        await db.ExecuteAsync(
            "DELETE FROM Products WHERE ProductId=@id",
            new { id });
    }
}