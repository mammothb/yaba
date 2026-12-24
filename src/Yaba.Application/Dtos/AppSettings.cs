namespace Yaba.Application.Dtos;

public sealed record AppSettings
{
    public int SchemaVersion { get; init; } = 1;
    public string BaseCurrency { get; init; } = "SGD";
}
