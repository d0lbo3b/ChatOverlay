using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.helix.data.requests;

public class StreamData {
    [JsonProperty("title")]
    public string Title { get; set; } = null!;
}