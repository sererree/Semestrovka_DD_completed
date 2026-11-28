using System.Net;
using System.Threading.Tasks;

namespace MiniHttpServer.Framework.Results
{
    public interface IHttpResult
    {
        Task ExecuteAsync(HttpListenerContext context);
    }
}