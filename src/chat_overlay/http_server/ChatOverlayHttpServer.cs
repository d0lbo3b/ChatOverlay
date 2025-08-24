using System.Net;
using System.Text;
using ChatOverlay.api.http_server;
using ChatOverlay.api.twitch.client;
using ChatOverlay.api.twitch.client.data;

namespace ChatOverlay.chat_overlay.http_server;

public class ChatOverlayHttpServer : HttpServer {
    private readonly ITwitchClient _twitchClient;
    private readonly List<string> _messages;
    private readonly object _lock = new object();
    

    public ChatOverlayHttpServer(string baseUrl, ITwitchClient twitchClient) : base(baseUrl) {
        _twitchClient = twitchClient;
        _messages = [];

        _twitchClient.OnMessageReceived += AppendMessages;
    }
    
    protected override void ProcessRequest(HttpListenerContext context) {
        var request = context.Request;
        var response = context.Response;

        try{
            if (request.Url == null) return;
            
            if (request.Url.AbsolutePath == "/") {
                ServeHome(response);
            }
            else {
                ServeNotFound(response);
            }
        }
        catch (Exception ex) {
            Console.WriteLine($"Error processing request: {ex.Message}");
            response.StatusCode = 500;
            response.Close();
        }
    }

    protected override void ServeHome(HttpListenerResponse response) {
        var text = GeneratePage();
        response.ContentType = "text/html";

        Write(response, text);
    }

    private void AppendMessages(object? sender, ChatMessage chatMessage) {
        var color = $"{chatMessage.Color.R}, {chatMessage.Color.G}, {chatMessage.Color.B}";
        
        var sb = new StringBuilder();
        
        sb.Append($"<span class='chat-user' style='color: rgb({color}); font-weight: bold;'>");
        
        sb.Append($"<span class='badge-container'>");
        foreach (var badge in chatMessage.Badges) {
            sb.Append($"<span class='badge'><img src='{badge.ImageX2Url}' alt='{badge.Title}' class='badge-image'></span>");
        }
        sb.AppendLine($"</span>");
        
        sb.Append($"<span class='username'>{chatMessage.Username}</span>");
        sb.Append($"</span>");
        sb.Append($"<span class='text'>: {chatMessage.Text}</span>");
        
        _messages.Add(sb.ToString());
    }
    
    private string GeneratePage() {
        lock (_lock) {
            var converted = new StringBuilder();
            foreach (var message in _messages) {
                converted.AppendLine($"<div class='message'>{message}</div>");
            }
            
            return $$"""
                      <!DOCTYPE html>
                      <html>
                      <head>
                          <meta http-equiv='refresh' content='1'>
                          <meta charset="UTF8">
                          <style>
                              html, body {
                                  background: transparent !important;
                                  margin: 0 !important;
                                  padding: 0 !important;
                                  width: 100% !important;
                                  height: 100% !important;
                                  overflow: hidden !important;
                              }

                              body {
                                  display: block !important;
                                  position: absolute !important;
                                  top: 0 !important;
                                  left: 0 !important;
                                  right: 0 !important;
                                  bottom: 0 !important;
                                  font-family: 'Arial', sans-serif;
                                  color: white;
                                  font-size: 40px !important;
                                  line-height: 1.2 !important;
                              }
                              
                              .messages {
                                  display: block !important;
                                  width: 100% !important;
                                  height: 100% !important;
                                  margin: 0 !important;
                                  padding: 20px !important;
                                  box-sizing: border-box !important;
                              }
                              
                              .message { 
                                  display: block !important;
                                  align-items: flex-start !important;
                                  width: 100% !important;
                                  margin: 15px 0 !important;
                                  padding: 0 !important;
                                  white-space: normal !important;
                                  font-size: 40px !important;
                                  line-height: 1.2 !important;
                              }
                                                  
                              .message span {
                                  display: inline !important;
                                  white-space: normal !important;
                                  text-shadow: 
                                      0 0 4px #000,
                                      0 0 4px #000,
                                      0 0 4px #000,
                                      0 0 4px #000,
                                      0 0 4px #000,
                                      0 0 4px #000 !important;
                                  vertical-align: middle !important;
                                  word-wrap: break-word !important;
                                  overflow-wrap: break-word !important;
                              }
                              
                              .badge-container {
                                  display: inline-flex !important;
                                  align-items: center !important;
                                  gap: 8px !important;
                                  padding: 0 !important;
                                  margin: 0 8px 0 0 !important;
                                  vertical-align: middle !important;
                                  height: 40px !important;
                                  flex-shrink: 0 !important;
                              }
                              
                              .badge {
                                   width: 36px !important;
                                   height: 36px !important;
                                   margin: 0 !important;
                                   padding: 0 !important;
                                   display: inline-block !important;
                                   image-rendering: crisp-edges;
                                   vertical-align: middle !important;
                                   object-fit: contain !important;
                                   flex-shrink: 0 !important;
                              }
                              
                              .username {
                                  font-size: 40px !important;
                                  vertical-align: middle !important;
                                  display: inline !important;
                                  white-space: normal !important;
                                  word-wrap: break-word !important;
                                  overflow-wrap: break-word !important;
                                  flex: 1 !important;
                                  min-width: 0 !important;
                              }
                              
                              .text {
                                  color: #ffffff !important;
                                  font-size: 40px !important;
                                  vertical-align: middle !important;
                                  display: inline !important;
                                  white-space: normal !important;
                                  word-wrap: break-word !important;
                                  overflow-wrap: break-word !important;
                                  flex: 1 !important;
                                  min-width: 0 !important;
                              }
                          </style>
                      </head>
                      <body>
                          <div class='messages'>{{converted}}</div>
                      </body>
                      </html>
                     """;
        }
    }
}