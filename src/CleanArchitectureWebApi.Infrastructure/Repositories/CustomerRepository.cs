using CleanArchitectureWebApi.Application.Interfaces;
using CleanArchitectureWebApi.Domain.Entities;
using Dapper;

namespace CleanArchitectureWebApi.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CustomerRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Customer>("SELECT * FROM Customers");
    }

    public async Task<Customer> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Customer>("SELECT * FROM Customers WHERE Id = @Id", new { Id = id.ToString() });
    }

    public async Task<Guid> AddAsync(Customer customer)
    {
        using var connection = _connectionFactory.CreateConnection();
        customer.Id = Guid.NewGuid();
        customer.CreatedAt = DateTime.UtcNow;
        var sql = "INSERT INTO Customers (Id, FullName, Email, Phone, CreatedAt) VALUES (@Id, @FullName, @Email, @Phone, @CreatedAt)";
        await connection.ExecuteAsync(sql, customer);
        return customer.Id;
    }

    public async Task<bool> UpdateAsync(Customer customer)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "UPDATE Customers SET FullName = @FullName, Email = @Email, Phone = @Phone WHERE Id = @Id";
        var affectedRows = await connection.ExecuteAsync(sql, customer);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "DELETE FROM Customers WHERE Id = @Id";
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id.ToString() });
        return affectedRows > 0;
    }
}
