using ChatOverlay.api.twitch.api.helix.data.requests;
using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.helix.data.responses;

public class RewardCreationResponse {
    [JsonProperty("data")]
    public List<RewardData> Data { get; set; } = null!;
}
