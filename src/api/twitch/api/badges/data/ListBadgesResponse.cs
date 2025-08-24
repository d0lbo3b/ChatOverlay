using ChatOverlay.api.twitch.api.badges.data.badge;
using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.badges.data;

public class ListBadgesResponse {
    [JsonProperty("data")]
    public Badge[] Data { get; private set; }
    
    
    public ListBadgesResponse(
        [JsonProperty("data")] Badge[] data) {
        Data = data;
    }
}