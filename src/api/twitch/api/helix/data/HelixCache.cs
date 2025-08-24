using ChatOverlay.api.twitch.api.basic;
using ChatOverlay.api.twitch.api.helix.data.responses.GetUserInfo;

namespace ChatOverlay.api.twitch.api.helix.data;

public class HelixCache {
    public FixedSizeDictionary<string, UserInfo> UserInfoTable { get; private set; }


    public HelixCache(int maxSize) {
        UserInfoTable = new FixedSizeDictionary<string, UserInfo>(maxSize);
    }
}