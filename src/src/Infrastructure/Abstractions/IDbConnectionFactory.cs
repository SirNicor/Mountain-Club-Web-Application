#nullable enable
using System.Data.Common;

namespace Infrastructure.Abstractions;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}