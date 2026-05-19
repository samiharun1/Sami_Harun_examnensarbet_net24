using Microsoft.Data.SqlClient;
using Sami_Harun_examnensarbet_net24.Models;
using Dapper;

namespace Sami_Harun_examnensarbet_net24.Controllers
{
   
    public class DapperProductRepository
    {
        private readonly string _connectionString;

        public DapperProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqlConnection GetConnection() => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var conn = GetConnection();
            return await conn.QueryAsync<Product>("SELECT * FROM Products");
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            using var conn = GetConnection();
            return await conn.QueryFirstOrDefaultAsync<Product>(
                "SELECT * FROM Products WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> CreateAsync(Product product)
        {
            using var conn = GetConnection();
            var sql = "INSERT INTO Products (Name, Price, Stock) VALUES (@Name, @Price, @Stock); SELECT SCOPE_IDENTITY();";
            return await conn.ExecuteScalarAsync<int>(sql, product);
        }

        public async Task UpdateAsync(Product product)
        {
            using var conn = GetConnection();
            var sql = "UPDATE Products SET Name = @Name, Price = @Price, Stock = @Stock WHERE Id = @Id";
            await conn.ExecuteAsync(sql, product);
        }

        public async Task DeleteAsync(int id)
        {
            using var conn = GetConnection();
            await conn.ExecuteAsync("DELETE FROM Products WHERE Id = @Id", new { Id = id });
        }
    }
}