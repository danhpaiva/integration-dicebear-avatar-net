using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using System.Text;
using Consumer.DiceBear.API.Controllers.Main;
using Consumer.DiceBear.Transversais.Helpers;

namespace Consumer.DiceBear.API.Helpers;

public class HelperMiddlewareLogs
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class MiddlewareLogs : Attribute, IAsyncActionFilter
    {
        private readonly string Controller;
        private readonly string method;
        private ClaimsPrincipal? User;
        private ILogger? _logger;

        /// <summary>
        /// Construtor da classe MiddlewareLogs
        /// </summary>
        public MiddlewareLogs(string Controller, string method)
        {
            this.Controller = Controller;
            this.method = method;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string? request_id = context.HttpContext.Request.Headers["x-request-id"];
            MainController controller = (MainController)context.Controller;
            _logger = controller._logger;
            User = context.HttpContext.User;
            if (_logger is not null)
            {
                List<KeyValuePair<string, object?>> escopo = new List<KeyValuePair<string, object?>> {
                    new ("Request", request_id),
                    new ("Controller", Controller),
                    new ("Metodo", method),
                    new ("Email", User.ObterUserEmail())
                };

                if (context.HttpContext.Request.Query.Keys.Count > 0)
                {
                    escopo.Add(new("QueryParams", context.HttpContext.Request.Query));
                }

                var body = "";
                if (context.HttpContext.Request.ContentLength > 0 && context.HttpContext.Request.Body.CanSeek)
                {
                    context.HttpContext.Request.EnableBuffering();

                    StreamReader? reader = null;
                    try
                    {
                        reader = new StreamReader(context.HttpContext.Request.Body, Encoding.UTF8, leaveOpen: true);
                        body = await reader.ReadToEndAsync();
                    }
                    catch (Exception)
                    {
                        // Se der erro ao ler o body, apenas ignore
                    }
                    finally
                    {
                        context.HttpContext.Request.Body.Position = 0;
                        if (reader != null)
                            reader.Dispose();
                    }
                    escopo.Add(new("Body", body));
                }

                _logger.BeginScope(escopo);
            }
            await next();
        }
    }
}