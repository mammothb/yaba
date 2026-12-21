using Yaba.Domain.Enums;

namespace Yaba.Domain.Entities;

public class Holding
{
    public required int Id { get; set; }
    public required string Name { get; set; }
    public required string Ticker { get; set; }
    public required HoldingStatus Status { get; set; }
    public required int PortfolioId { get; set; }
}
