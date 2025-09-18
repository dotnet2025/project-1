using CleanArchitectureWebApi.Application.Interfaces;
using CleanArchitectureWebApi.Domain.Entities;
using Dapper;

namespace CleanArchitectureWebApi.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CategoryRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Category>("SELECT * FROM Categories");
    }

    public async Task<Category> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Category>("SELECT * FROM Categories WHERE Id = @Id", new { Id = id.ToString() });
    }

    public async Task<Guid> AddAsync(Category category)
    {
        using var connection = _connectionFactory.CreateConnection();
        category.Id = Guid.NewGuid();
        var sql = "INSERT INTO Categories (Id, Name, Description) VALUES (@Id, @Name, @Description)";
        await connection.ExecuteAsync(sql, new { category.Id, category.Name, category.Description });
        return category.Id;
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "UPDATE Categories SET Name = @Name, Description = @Description WHERE Id = @Id";
        var affectedRows = await connection.ExecuteAsync(sql, category);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "DELETE FROM Categories WHERE Id = @Id";
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id.ToString() });
        return affectedRows > 0;
    }
}
