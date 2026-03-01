using Dapper;
using SalesMVC.Models;
using SalesMVC.Data;

namespace SalesMVC.Repositories
{
    public class CustomerRepository
    {
        private readonly DapperContext _context;

        public CustomerRepository(DapperContext context)
        {
            _context = context;
        }

        // ===============================
        // Get All Customers
        // ===============================
        public async Task<IEnumerable<CustomerVM>> GetAll()
        {
            using var db = _context.CreateConnection();

            var sql = @"
        SELECT 
            c.CustomerId,
            c.CustomerName,
            ct.TypeName
        FROM Customers c
        JOIN CustomerTypes ct
            ON ct.CustomerTypeId = c.CustomerTypeId
        ORDER BY c.CustomerName";

            return await db.QueryAsync<CustomerVM>(sql);
        }

        // ===============================
        // Get Customer By Id
        // ===============================
        public async Task<Customer> GetById(int id)
        {
            using var db = _context.CreateConnection();

            var sql = @"
                SELECT *
                FROM Customers
                WHERE CustomerId = @id";

            return await db.QueryFirstOrDefaultAsync<Customer>(
                sql,
                new { id });
        }

        // ===============================
        // Get Customer Types
        // ===============================
        public async Task<IEnumerable<PriceType>> GetPriceTypes()
        {
            using var db = _context.CreateConnection();

            var sql = @"
                SELECT 
                    CustomerTypeId,
                    TypeName
                FROM CustomerTypes";

            return await db.QueryAsync<PriceType>(sql);
        }

        // ===============================
        // Add Customer
        // ===============================
        public async Task Add(Customer customer)
        {
            using var db = _context.CreateConnection();

            var sql = @"
                INSERT INTO Customers
                (CustomerName, CustomerTypeId)
                VALUES
                (@CustomerName, @CustomerTypeId)";

            await db.ExecuteAsync(sql, customer);
        }

        // ===============================
        // Update Customer
        // ===============================
        public async Task Update(Customer customer)
        {
            using var db = _context.CreateConnection();

            var sql = @"
                UPDATE Customers
                SET CustomerName = @CustomerName,
                    CustomerTypeId = @CustomerTypeId
                WHERE CustomerId = @CustomerId";

            await db.ExecuteAsync(sql, customer);
        }

        // ===============================
        // Delete Customer
        // ===============================
        public async Task Delete(int id)
        {
            using var db = _context.CreateConnection();

            var sql = @"
                DELETE FROM Customers
                WHERE CustomerId = @id";

            await db.ExecuteAsync(sql, new { id });
        }
    }
}