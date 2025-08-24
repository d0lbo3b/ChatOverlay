using ChatOverlay.api.twitch.api.helix.data.requests;
using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.helix.data.responses;

public class ClipCreationResponse {
    [JsonProperty("data")]
    public List<ClipData>? Data { get; set; }
}