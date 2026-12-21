using Yaba.Domain.Entities;

namespace Yaba.Application.Ports.Outbound;

public interface IPortfolioRepository
{
    IReadOnlyList<Portfolio> GetPortfolios();
}
