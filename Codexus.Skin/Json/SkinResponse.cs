using System.Text.Json.Serialization;
using Codexus.Cipher.Entities.WPFLauncher.NetGame.Skin;

namespace Codexus.Skin.Json;

public class SkinResponse
{
    [JsonPropertyName("player_id")] public string PlayerId { get; set; } = string.Empty;
    
    [JsonPropertyName("skin_id")] public string SkinId { get; set; } = string.Empty;

    [JsonPropertyName("skin_url")] public string SkinUrl { get; set; } = string.Empty;

    [JsonPropertyName("skin_mode")] public EnumSkinMode SkinMode { get; set; } = EnumSkinMode.Default;
}