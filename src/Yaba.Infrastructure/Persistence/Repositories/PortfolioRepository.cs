using System.Data;
using Dapper;
using Yaba.Application.Ports.Outbound;
using Yaba.Domain.Entities;

namespace Yaba.Infrastructure.Persistence.Repositories;

public class PortfolioRepository(IDbConnection connection) : IPortfolioRepository
{
    private readonly IDbConnection _connection = connection;

    public IReadOnlyList<Portfolio> GetPortfolios()
    {
        string sql = "SELECT * FROM Portfolios;";
        List<Portfolio> result = [.. _connection.Query<Portfolio>(sql)];
        return result;
    }
}
