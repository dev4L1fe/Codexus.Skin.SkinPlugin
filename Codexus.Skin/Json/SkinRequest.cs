using System.Text.Json.Serialization;

namespace Codexus.Skin.Json;

public class SkinRequest
{
    [JsonPropertyName("target_id")] public string TargetId { get; set; } = string.Empty;
}