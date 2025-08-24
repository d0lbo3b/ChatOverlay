using ChatOverlay.api.twitch.api.badges;
using ChatOverlay.api.twitch.api.event_sub;
using ChatOverlay.api.twitch.api.event_sub.subscription_data.events.chat_message;
using ChatOverlay.api.twitch.api.helix;
using ChatOverlay.api.twitch.client.commands;
using ChatOverlay.api.twitch.client.commands.data;
using ChatOverlay.api.twitch.client.credentials;
using ChatOverlay.api.twitch.event_sub;
using ChatMessage = ChatOverlay.api.twitch.client.data.ChatMessage;

namespace ChatOverlay.api.twitch.client;

public enum LogLevel {
    Info,
    Error,
    Warning,
}

public class TwitchClient : ITwitchClient {
    private readonly CommandParser _commandParser;
    private TwitchEventSubWebSocket? _websocket;
    
    public FullCredentials? Credentials { get; private set; }

    public event EventHandler<ChatMessage>? OnMessageReceived;
    public event EventHandler<Command>? OnCommandReceived;
    public event EventHandler? OnConnected;
    public event EventHandler<string>? OnDisconnected;
    public event EventHandler<string>? OnError;
    
    
    public TwitchClient(char? commandIdentifier = null) {
        _commandParser = new CommandParser(commandIdentifier);
        InitializeWebSocket();
    }

    public async Task Initialize(FullCredentials credentials) {
        var creds = new ConnectionCredentials(credentials.Channel, credentials.Oauth, credentials.ChannelOauth);
        await Initialize(creds);
    }

    public async Task Initialize(string oauth) {
        var validateResponse = await Helix.ValidateOauth(oauth, OnError);
        if (validateResponse == null) return;

        var credentials = new ConnectionCredentials(validateResponse.Login, oauth, oauth);
        await Initialize(credentials);
    }
    
    public async Task Initialize(ConnectionCredentials credentials) {
        try {
            if (_websocket == null) return;
            
            var validateResponse = await Helix.ValidateOauth(credentials.Oauth, OnError);
            if (validateResponse == null) return;

            var channelInfo = await Helix.GetUserInfoByUsername(
                                                         credentials.Channel,
                                                         credentials.Oauth,
                                                         validateResponse.ClientId,
                                                         OnError
                                                         );
            if (channelInfo == null) return;
            
            Credentials = new FullCredentials(
                                              validateResponse.Login,
                                              credentials.Channel,
                                              credentials.Oauth,
                                              credentials.ChannelOauth,
                                              validateResponse.ClientId,
                                              validateResponse.UserId,
                                              channelInfo.Id
                                             );
    
            await _websocket.ConnectAsync();
            _websocket.OnSessionStarted += SubscribeToChat;
            return;
        
            async void SubscribeToChat(object? sender, EventArgs e) {
                try {
                    var result = await EventSub.SubscribeToChannelChat(_websocket.SessionId, Credentials, OnError);
                    if (result?.Id == null) return;
                
                    _websocket.SetSubscriptionId(result.Id);
                    _websocket.OnSessionStarted -= SubscribeToChat;
                    OnConnected?.Invoke(this, EventArgs.Empty);
                }
                catch (Exception ex) {
                    OnError?.Invoke(this, $"Error while subscribing to a chat. {ex.Message}");
                }
            }
        }
        catch (Exception e) {
            OnError?.Invoke(this, $"Error while initializing. {e.Message}");
        }
    }

    public async Task Reconnect() {
        if (Credentials == null) return;
        
        UnSubscribe();
        await Disconnect(true);

        InitializeWebSocket();
        await Initialize(Credentials);
    }

    public async Task Disconnect() {
        await Disconnect(false);
    }
    
    private async Task Disconnect(bool reconnect) {
        if (_websocket?.SubscriptionId == null
         || Credentials == null) {
            return;
        }
        
        UnSubscribe();
        await EventSub.EventSubUnSubscribe(
                                           _websocket.SubscriptionId, 
                                           Credentials, 
                                           OnError
                                        );
        await _websocket.DisconnectAsync();
        
        if (reconnect) return;
        OnDisconnected?.Invoke(this, "Disconnected.");
    }
    
    public async Task SendMessage(string message) {
        if (Credentials == null) {
            OnError?.Invoke(this, "Couldn't send a message. Not initialized.");
            return;
        }
        
        await Helix.SendMessage(
                                   message, 
                                   Credentials, 
                                   OnError
                                   );
    }
    
    public async Task SendReply(string replyId, string message) {
        if (Credentials == null) {
            OnError?.Invoke(this, "Couldn't send a message. Not initialized.");
            return;
        }
        
        await Helix.SendReply(
                                 message,
                                 replyId,
                                 Credentials,
                                 OnError
                                 );
    }

    public bool SetCommandIdentifier(char identifier) {
        return _commandParser.SetCommandIdentifier(identifier);
    }

    public async Task UpdateChannel(string username) {
        var userId = await ValidateUser(username, OnError);
        if (userId == null) return;
        
        Credentials?.UpdateChannel(username);
        Credentials?.UpdateChannelId(userId);
    }
    
    public async Task UpdateOauth(string oauth) {
        var response = await Helix.ValidateOauth(oauth, OnError);
        if (response == null) return;
        
        Credentials?.UpdateOauth(oauth);
        Credentials?.UpdateUsername(response.Login);
        Credentials?.UpdateUserId(response.UserId);
        Credentials?.UpdateClientId(response.ClientId);
    }

    public async Task UpdateChannelOauth(string oauth) {
        var response = await Helix.ValidateOauth(oauth, OnError);
        if (response == null) return;
        
        Credentials?.UpdateChannelOauth(oauth);
        Credentials?.UpdateChannel(response.Login);
        Credentials?.UpdateChannelId(response.UserId);
    }

    private void InitializeWebSocket() {
        _websocket = new TwitchEventSubWebSocket();
        Subscribe();
    }
    
    private async Task<string?> ValidateUser(string username, EventHandler<string>? callback = null) {
        if (Credentials == null) {
            callback?.Invoke(this, "Cannot update a username before initializing a client.");
            return null;
        }
        
        var userId = await Helix.GetUserId(username, Credentials);
        if (userId == null) {
            callback?.Invoke(this, "User doesn't exist.");
        }

        return userId;
    }
    
    private async void HandleChatMessage(object? sender, ChatMessageEvent? chatMessageEvent) {
        try {
            if (chatMessageEvent == null
             || Credentials == null
             || (chatMessageEvent.UserId.Equals(Credentials.UserId) && !Credentials.Oauth.Equals(Credentials.ChannelOauth))) return;

            var globalBadges = await Badges.ListGlobalBadges(Credentials, (o, message) => {
                                                                              OnError?.Invoke(o, message);
                                                                          });
            if (globalBadges == null) return;
            
            var channelBadges = await Badges.ListChannelBadges(Credentials, (o, message) => {
                                                                               OnError?.Invoke(o, message);
                                                                           });
            if (channelBadges == null) return;
            
            OnMessageReceived?.Invoke(
                                      this,
                                      ChatMessage.Create(
                                                         chatMessageEvent,
                                                         globalBadges.Data,
                                                         channelBadges.Data)
                                     );
        }
        catch (Exception e) {
            OnError?.Invoke(this, $"Exception while handling a chat message. {e.Message}");
        }
    }

    private void HandleChatCommand(object? sender, ChatMessage chatMessage) {
        var command = _commandParser.Parse(chatMessage);
        if (command == null) return;
        
        OnCommandReceived?.Invoke(
                                  this,
                                  command
                                  );
    }
    
    private void Subscribe() {
        if (_websocket == null) return;
        
        _websocket.OnWebSocketError += OnWebSocketError;
        _websocket.OnChatMessageReceived += HandleChatMessage;
        _websocket.OnConnectionClosed += OnConnectionClosed;
        
        OnMessageReceived += HandleChatCommand;
    }

    private void UnSubscribe() {
        if (_websocket == null) return;
        
        _websocket.OnWebSocketError -= OnWebSocketError;
        _websocket.OnChatMessageReceived -= HandleChatMessage;
        _websocket.OnConnectionClosed -= OnConnectionClosed;
        
        OnMessageReceived -= HandleChatCommand;
    }

    private void OnWebSocketError(object? sender, string message) {
        OnError?.Invoke(sender, message);
    }
    
    private void OnConnectionClosed(object? sender, string message) {
        OnDisconnected?.Invoke(sender, message);
    }
}