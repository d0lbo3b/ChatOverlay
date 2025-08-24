using ChatOverlay.api.twitch.api.helix.data.requests.chat_subscription;
using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.event_sub.subscription_data.subscription;

public class EventSubData {
    [JsonProperty("data")]
    public EventSubPayload[] Data { get; set; } 
    
    
    [JsonConstructor]
    public EventSubData(
        [JsonProperty("data")] EventSubPayload[] data) {
        Data = data;
    }
}