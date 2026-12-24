using System.Text.Json.Serialization;
using Yaba.Application.Dtos;

namespace Yaba.Infrastructure.Settings;

[JsonSourceGenerationOptions(
    WriteIndented = true,
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase
)]
[JsonSerializable(typeof(AppSettings))]
internal sealed partial class JsonSettingsContext : JsonSerializerContext;
