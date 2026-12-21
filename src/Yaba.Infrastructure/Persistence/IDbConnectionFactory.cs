using System.Data;

namespace Yaba.Infrastructure.Persistence;

public interface IDbConnectionFactory
{
    IDbConnection Create();
}
