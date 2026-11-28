using System.Net;
using MiniHttpServer.Framework.Results;

namespace MyHttpServer.Framework.Results;
public sealed class RedirectResult(string location, HttpStatusCode status = HttpStatusCode.Redirect) : IHttpResult
{
    public Task ExecuteAsync(HttpListenerContext context)
    {
        context.Response.StatusCode = (int)status;
        context.Response.RedirectLocation = location;
        context.Response.ContentLength64 = 0;
        return Task.CompletedTask;
    }
}
