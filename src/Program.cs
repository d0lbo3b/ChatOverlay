using ChatOverlay.api.twitch.client;
using ChatOverlay.chat_overlay.http_server;

namespace ChatOverlay;

internal static class Program {
    public static async Task Main() {
        const string baseUrl = "http://localhost:6969/";

        Console.Write("Oauth: ");
        var oauth = Console.ReadLine();
        Console.Clear();
        if (string.IsNullOrEmpty(oauth)) {
            Console.WriteLine("Suplied oauth token is empty.");
            return;
        }
        
        var twitchClient = new TwitchClient();
        await twitchClient.Initialize(oauth);
        
        var httpServer = new ChatOverlayHttpServer(baseUrl, twitchClient);
        
        Console.WriteLine($"Server started at {baseUrl}");
        httpServer.Start();
        Console.ReadLine();
    }
}