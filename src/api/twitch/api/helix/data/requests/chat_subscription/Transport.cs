using Newtonsoft.Json;

namespace ChatOverlay.api.twitch.api.helix.data.requests.chat_subscription;

public class Transport {
    [JsonProperty("method")]
    public string Method { get; private set; }
    
    [JsonProperty("session_id")]
    public string? SessionId { get; private set; }
    
    
    public Transport(string method, string? sessionId) {
        Method = method;
        SessionId = sessionId;
    }
}