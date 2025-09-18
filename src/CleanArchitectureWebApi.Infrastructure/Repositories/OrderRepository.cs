using CleanArchitectureWebApi.Application.Interfaces;
using CleanArchitectureWebApi.Domain.Entities;
using Dapper;
using System.Data;

namespace CleanArchitectureWebApi.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OrderRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT * FROM Orders";
        var orders = await connection.QueryAsync<Order>(sql);
        return orders;
    }

    public async Task<Order> GetByIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT * FROM Orders WHERE Id = @Id; SELECT * FROM OrderItems WHERE OrderId = @Id";

        using var multi = await connection.QueryMultipleAsync(sql, new { Id = id.ToString() });

        var order = await multi.ReadSingleOrDefaultAsync<Order>();
        if (order != null)
        {
            order.OrderItems = (await multi.ReadAsync<OrderItem>()).ToList();
        }

        return order;
    }

    public async Task<Guid> AddAsync(Order order)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            order.Id = Guid.NewGuid();
            order.OrderDate = DateTime.UtcNow;
            var orderSql = "INSERT INTO Orders (Id, CustomerId, OrderDate, TotalAmount) VALUES (@Id, @CustomerId, @OrderDate, @TotalAmount)";
            await connection.ExecuteAsync(orderSql, order, transaction);

            foreach (var item in order.OrderItems)
            {
                item.Id = Guid.NewGuid();
                item.OrderId = order.Id;
                var itemSql = "INSERT INTO OrderItems (Id, OrderId, ProductId, Quantity, UnitPrice) VALUES (@Id, @OrderId, @ProductId, @Quantity, @UnitPrice)";
                await connection.ExecuteAsync(itemSql, item, transaction);
            }

            transaction.Commit();
            return order.Id;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Order order)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var orderSql = "UPDATE Orders SET CustomerId = @CustomerId, OrderDate = @OrderDate, TotalAmount = @TotalAmount WHERE Id = @Id";
            await connection.ExecuteAsync(orderSql, order, transaction);

            var deleteItemsSql = "DELETE FROM OrderItems WHERE OrderId = @OrderId";
            await connection.ExecuteAsync(deleteItemsSql, new { OrderId = order.Id.ToString() }, transaction);

            foreach (var item in order.OrderItems)
            {
                item.Id = Guid.NewGuid();
                item.OrderId = order.Id;
                var itemSql = "INSERT INTO OrderItems (Id, OrderId, ProductId, Quantity, UnitPrice) VALUES (@Id, @OrderId, @ProductId, @Quantity, @UnitPrice)";
                await connection.ExecuteAsync(itemSql, item, transaction);
            }

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        try
        {
            var deleteItemsSql = "DELETE FROM OrderItems WHERE OrderId = @OrderId";
            await connection.ExecuteAsync(deleteItemsSql, new { OrderId = id.ToString() }, transaction);

            var deleteOrderSql = "DELETE FROM Orders WHERE Id = @Id";
            await connection.ExecuteAsync(deleteOrderSql, new { Id = id.ToString() }, transaction);

            transaction.Commit();
            return true;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
