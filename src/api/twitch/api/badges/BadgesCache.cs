using ChatOverlay.api.twitch.api.badges.data;

namespace ChatOverlay.api.twitch.api.badges;

public class BadgesCache {
    public ListBadgesResponse? GlobalBadges { get; private set; }
    public ListBadgesResponse? ChannelBadges { get; private set; }


    public void CacheGlobalEmotes(ListBadgesResponse badges) {
        GlobalBadges = badges;
    }

    public void CacheChannelEmotes(ListBadgesResponse badges) {
        ChannelBadges = badges;
    }
}