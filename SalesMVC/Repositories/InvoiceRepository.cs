using Dapper;
using SalesMVC.Data;
using SalesMVC.Models;

namespace SalesMVC.Repositories;

public class InvoiceRepository
{
    private readonly DapperContext _context;

    public InvoiceRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<int> CreateInvoice(
        string customerName,
        decimal total)
    {
        using var db = _context.CreateConnection();

        var sql = @"
        INSERT INTO Invoices(CustomerName,TotalAmount)
        VALUES(@customerName,@total);

        SELECT CAST(SCOPE_IDENTITY() as int);";

        return await db.ExecuteScalarAsync<int>(
            sql,
            new { customerName, total });
    }

    public async Task AddItem(
        int invoiceId,
        InvoiceItem item)
    {
        using var db = _context.CreateConnection();

        var sql = @"
        INSERT INTO InvoiceItems
        (InvoiceId,ProductName,Quantity,Price,Total)
        VALUES
        (@invoiceId,@ProductName,
         @Quantity,@Price,@Total)";

        await db.ExecuteAsync(sql,
            new
            {
                invoiceId,
                item.ProductName,
                item.Quantity,
                item.Price,
                item.Total
            });
    }
}