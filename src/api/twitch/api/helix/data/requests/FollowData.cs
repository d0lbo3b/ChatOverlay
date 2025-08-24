using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.helix.data.requests;

public class FollowData {
    [JsonProperty("followed_at")]
    public DateTime FollowedAt { get; set; }
}