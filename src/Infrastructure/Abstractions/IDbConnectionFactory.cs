using System.Data;

namespace Infrastructure.Abstractions;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
