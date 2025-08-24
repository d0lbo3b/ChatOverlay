using System.Net;
using System.Text;

namespace ChatOverlay.api.http_server;

public abstract class HttpServer : IHttpServer{
    private readonly HttpListener _listener;

    protected HttpServer(string baseUrl) {
        _listener = new HttpListener();
        _listener.Prefixes.Add(baseUrl);
    }

    public virtual void Start() {
        _listener.Start();
        
        ThreadPool.QueueUserWorkItem(_ => {
            try {
                while (_listener.IsListening) {
                    var context = _listener.GetContext();
                    ThreadPool.QueueUserWorkItem(c => {
                                                     if (c == null) return;
                                                     ProcessRequest((HttpListenerContext)c);
                                                 }, context);
                }
            }
            catch (Exception ex) {
                Console.WriteLine($"Error: {ex.Message}");
            }
        });
    }

    public void Stop() {
        _listener.Stop();
        _listener.Close();
    }

    protected virtual void ProcessRequest(HttpListenerContext context) {
        var request = context.Request;
        var response = context.Response;

        try{
            if (request.Url == null) return;

            string responseString;
            if (request.Url.AbsolutePath == "/") {
                responseString = "<html><body><h1>Hello from C# HTTP Server!</h1>" +
                               "<p>Current time: " + DateTime.Now + "</p>" +
                               "</body></html>";
                response.ContentType = "text/html";
            }
            else {
                responseString = "<html><body><h1>404.</h1>" +
                                 "<p>No page found.</p>" +
                                 "</body></html>";
                response.ContentType = "text/html";
                response.StatusCode = 404;
            }
            
            var buffer = Encoding.UTF8.GetBytes(responseString);
            response.ContentLength64 = buffer.Length;

            using var output = response.OutputStream;
            output.Write(buffer, 0, buffer.Length);
        }
        catch (Exception ex) {
            Console.WriteLine($"Error processing request: {ex.Message}");
            response.StatusCode = 500;
            response.Close();
        }
    }

    protected virtual void ServeHome(HttpListenerResponse response) {
        var text = "<html><body>" +
                   "<p>Current time: " + DateTime.Now + "</p>" + 
                   "</body></html>";
        response.ContentType = "text/html";

        Write(response, text);
    }
    
    protected virtual void ServeNotFound(HttpListenerResponse response) {
        const string text = "<html><body><h1>404.</h1>" + 
                            "<p>No page found.</p>" + 
                            "</body></html>";
        response.ContentType = "text/html";
        response.StatusCode = 404;

        Write(response, text);
    }

    protected void Write(HttpListenerResponse response, string text) {
        var buffer = Encoding.UTF8.GetBytes(text);
        response.ContentLength64 = buffer.Length;
        
        using var output = response.OutputStream;
        output.Write(buffer, 0, buffer.Length);
    }
}