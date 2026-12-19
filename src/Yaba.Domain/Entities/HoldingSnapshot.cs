namespace Yaba.Domain.Entities;

public class HoldingSnapshot
{
    public required int Id { get; set; }
    public required decimal Amount { get; set; }
    public required DateTimeOffset AsOf { get; set; }
    public required int HoldingId { get; set; }
}
