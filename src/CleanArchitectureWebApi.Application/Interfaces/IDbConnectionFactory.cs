using System.Data;

namespace CleanArchitectureWebApi.Application.Interfaces;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
