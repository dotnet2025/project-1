using CleanArchitectureWebApi.Application.Interfaces;
using CleanArchitectureWebApi.Domain.Entities;
using Dapper;

namespace CleanArchitectureWebApi.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ProductRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Product>("SELECT * FROM Products");
    }

    public async Task<Product> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Product>("SELECT * FROM Products WHERE Id = @Id", new { Id = id.ToString() });
    }

    public async Task<Guid> AddAsync(Product product)
    {
        using var connection = _connectionFactory.CreateConnection();
        product.Id = Guid.NewGuid();
        product.CreatedAt = DateTime.UtcNow;
        var sql = "INSERT INTO Products (Id, Name, Price, CategoryId, CreatedAt, IsActive) VALUES (@Id, @Name, @Price, @CategoryId, @CreatedAt, @IsActive)";
        await connection.ExecuteAsync(sql, product);
        return product.Id;
    }

    public async Task<bool> UpdateAsync(Product product)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "UPDATE Products SET Name = @Name, Price = @Price, CategoryId = @CategoryId, IsActive = @IsActive WHERE Id = @Id";
        var affectedRows = await connection.ExecuteAsync(sql, product);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "DELETE FROM Products WHERE Id = @Id";
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id.ToString() });
        return affectedRows > 0;
    }
}
