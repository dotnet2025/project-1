using Dapper;
using CleanArchitectureWebApi.Application.Interfaces;

namespace CleanArchitectureWebApi.Infrastructure.Data;

public class DatabaseInitializer
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DatabaseInitializer(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public void Initialize()
    {
        using var connection = _connectionFactory.CreateConnection();
        connection.Open();

        var sql = """
        CREATE TABLE IF NOT EXISTS Categories (
            Id TEXT PRIMARY KEY,
            Name TEXT NOT NULL,
            Description TEXT
        );

        CREATE TABLE IF NOT EXISTS Products (
            Id TEXT PRIMARY KEY,
            Name TEXT NOT NULL,
            Price REAL NOT NULL,
            CategoryId TEXT NOT NULL,
            CreatedAt TEXT NOT NULL,
            IsActive INTEGER NOT NULL,
            FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
        );

        CREATE TABLE IF NOT EXISTS Customers (
            Id TEXT PRIMARY KEY,
            FullName TEXT NOT NULL,
            Email TEXT NOT NULL,
            Phone TEXT,
            CreatedAt TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Orders (
            Id TEXT PRIMARY KEY,
            CustomerId TEXT NOT NULL,
            OrderDate TEXT NOT NULL,
            TotalAmount REAL NOT NULL,
            FOREIGN KEY (CustomerId) REFERENCES Customers(Id)
        );

        CREATE TABLE IF NOT EXISTS OrderItems (
            Id TEXT PRIMARY KEY,
            OrderId TEXT NOT NULL,
            ProductId TEXT NOT NULL,
            Quantity INTEGER NOT NULL,
            UnitPrice REAL NOT NULL,
            FOREIGN KEY (OrderId) REFERENCES Orders(Id),
            FOREIGN KEY (ProductId) REFERENCES Products(Id)
        );
        """;

        connection.Execute(sql);
    }
}
