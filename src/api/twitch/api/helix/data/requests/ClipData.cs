using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.helix.data.requests;

public class ClipData {
    [JsonProperty("id")]
    public string? Id { get; set; }
    
    [JsonProperty("edit_url")]
    public string? EditUrl { get; set; }
}