using ChatOverlay.api.twitch.api.helix.data.requests;
using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.helix.data.responses;

public class StreamResponse {
    [JsonProperty("data")]
    public List<StreamData?> Data { get; set; } = null!;
}