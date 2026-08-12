using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Serilog;
using Serilog.Exceptions;
using Serilog.Formatting.Json;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Threading.RateLimiting;
using Consumer.DiceBear.API.Helpers;
using Consumer.DiceBear.API.Helpers.ApiGatewayConfig;
using Consumer.DiceBear.Integracoes.Implementation;
using Consumer.DiceBear.Integracoes.Interface;
using Consumer.DiceBear.Integracoes.Settings;
using Consumer.DiceBear.Servico.Implementacao;
using Consumer.DiceBear.Servico.Interface;
using Consumer.DiceBear.Transversais;

namespace Consumer.DiceBear.API
{
    /// <summary>
    /// Classe principal responsável pela configuração e inicialização da aplicação.
    /// </summary>
    public static class Program
    {
        /// <summary>
        /// Método principal que inicializa e executa a aplicação web.
        /// </summary>
        /// <param name="args">Argumentos de linha de comando.</param>
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddHealthChecks();
            var ambiente = builder.Configuration["AMBIENTE"];
            var pathBase = string.IsNullOrWhiteSpace(ambiente) ? "" : $"/{ambiente}";

            AdicionandoLog(builder);
            TratamentoCors(builder);
            AddAdvancedRateLimit(builder);

            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

            DiceBearInstaller(builder);
            builder.Services.Configure<ApiGatewayConfig>(builder.Configuration.GetSection("ApiGateway"));

            // Adiciona serviços customizados ao container.
            AdicionandoServicos(builder);

            builder.Services.AddControllers();
            // Configuração do Swagger/OpenAPI.
            builder.Services.AddEndpointsApiExplorer();

            AdicionandoSwagger(builder, pathBase);

            builder.Services.AddApplicationInsightsTelemetry();

            var app = builder.Build();

            //se quiser configurar um path base, descomente a linha abaixo
            //app.UsePathBase(pathBase);

            if (!app.Environment.IsProduction())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            ConfigurarCultura(app);

            OptionsRouteConfiguration(builder, app);

            app.UseRouting();
            app.UseCors("AllowedOrigins");
            app.UseRateLimiter();

            app.UseHealthChecks("/", app.Environment.HealthCheckOptions());

            app.MapControllers();

            app.Run();
        }

        /// <summary>
        /// Configura o middleware para lidar com requisições HTTP OPTIONS.
        /// </summary>
        /// <param name="builder">Instância do <see cref="WebApplicationBuilder"/>.</param>
        /// <param name="app">Instância do <see cref="WebApplication"/>.</param>
        private static void OptionsRouteConfiguration(WebApplicationBuilder builder, WebApplication app)
        {
            app.Use(async (context, next) =>
            {
                if (context.Request.Method == HttpMethods.Options)
                {
                    context.Response.StatusCode = StatusCodes.Status200OK;
                    context.Response.Headers.Append("Access-Control-Allow-Origin", (builder.Configuration["CorsSettings:Origin"] ?? string.Empty).Replace("'", "").Split(','));
                    context.Response.Headers.Append("Access-Control-Allow-Methods", "GET, POST, PATCH, PUT, DELETE, OPTIONS");
                    context.Response.Headers.Append("Access-Control-Allow-Headers", (builder.Configuration["CorsSettings:Headers"] ?? string.Empty).Replace("'", "").Split(','));
                    await context.Response.CompleteAsync();
                    return;
                }

                await next();
            });
        }

        /// <summary>
        /// Configura as dependências relacionadas à API de avatares DiceBear.
        /// </summary>
        /// <param name="builder">Instância do <see cref="WebApplicationBuilder"/>.</param>
        private static void DiceBearInstaller(WebApplicationBuilder builder)
        {
            builder.Services.Configure<DiceBearSettings>(builder.Configuration.GetSection(nameof(DiceBearSettings)));
            builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<DiceBearSettings>>().Value);
        }

        private static void AddAdvancedRateLimit(WebApplicationBuilder builder)
        {
            int permitLimit = int.Parse(builder.Configuration["APIInfo:RequisitionsRateLimiter"] ?? "40");

            // Rate Limiting
            builder.Services.AddRateLimiter(options =>
            {
                options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                {
                    // Partição por IP — cada endereço tem seu próprio bucket
                    var ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: $"ip:{ip}",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = permitLimit,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 5,
                            QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                        });
                });

                // Configura resposta para requisições rejeitadas
                options.OnRejected = async (context, token) =>
                {
                    var localizer = context.HttpContext.RequestServices
                        .GetRequiredService<IStringLocalizer<Mensagens>>();

                    context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                    context.HttpContext.Response.ContentType = "application/json";

                    var resposta = JsonSerializer.Serialize(new
                    {
                        titulo = localizer["LimiteRequisicoesTitulo"].Value,
                        mensagem = localizer["LimiteRequisicoesMensagem"].Value,
                        sucesso = false
                    });

                    await context.HttpContext.Response.WriteAsync(resposta, token);
                };
            });
        }

        /// <summary>
        /// Configura o CORS da aplicação.
        /// </summary>
        /// <param name="builder">Instância do <see cref="WebApplicationBuilder"/>.</param>
        private static void TratamentoCors(WebApplicationBuilder builder)
        {
            var headers = (builder.Configuration["CorsSettings:Headers"] ?? "").Replace("'", "").Split(',');
            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowedOrigins", policy =>
                {
                    policy.WithOrigins((builder.Configuration["CorsSettings:Origin"] ?? "").Replace("'", "").Split(',')) //TODO PREENCHER COM OS DOMÍNIOS PERMITIDOS
                          .AllowAnyMethod()
                          .WithHeaders(headers);
                });
            });
        }

        /// <summary>
        /// Configura o Swagger/OpenAPI para a aplicação.
        /// </summary>
        /// <param name="builder">Instância do <see cref="WebApplicationBuilder"/>.</param>
        private static void AdicionandoSwagger(WebApplicationBuilder builder, string pathBase)
        {
            builder.Services.AddSwaggerGen(options =>
            {
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = builder.Configuration["APIInfo:Title"],
                    Version = builder.Configuration["APIInfo:Version"],
                    Description = builder.Configuration["APIInfo:Description"],
                    Contact = new OpenApiContact
                    {
                        Name = builder.Configuration["APIInfo:Contact:Name"],
                        Email = builder.Configuration["APIInfo:Contact:Email"],
                        Url = string.IsNullOrWhiteSpace(builder.Configuration["APIInfo:Contact:Url"])
                            ? null
                            : new Uri(builder.Configuration["APIInfo:Contact:Url"]!)
                    }
                });
                options.IncludeXmlComments(xmlPath);

                //Se quiser configurar um server/prefixo de caminho específico, descomente abaixo
                //options.AddServer(new OpenApiServer
                //{
                //    Url = pathBase
                //});

                // Adiciona o Operation Filter
                options.OperationFilter<ApiGatewayIntegrationFilter>();

                // Adiciona o Document Filter
                options.DocumentFilter<ApiGatewayDocumentFilter>(builder.Configuration);
            });
        }

        /// <summary>
        /// Configura o Serilog e o logging da aplicação.
        /// </summary>
        /// <param name="builder">Instância do <see cref="WebApplicationBuilder"/>.</param>
        private static void AdicionandoLog(WebApplicationBuilder builder)
        {
            builder.Host.UseSerilog((hostContext, services, configuration) =>
            {
                configuration.WriteTo.File(new JsonFormatter(), "Logs/Log.json"); // Log para arquivo
                configuration.WriteTo.Console(new JsonFormatter(renderMessage: true)); // Log para console
                configuration.Enrich.FromLogContext()
                             .Enrich.WithExceptionDetails()
                             .Enrich.WithMachineName()
                             .Enrich.WithEnvironmentUserName();
            }).ConfigureLogging(logging =>
            {
                logging.AddDebug();

                logging.AddSimpleConsole(options =>
                {
                    options.IncludeScopes = true;
                    options.SingleLine = true;
                    options.TimestampFormat = "HH:mm:ss ";
                });
            });
        }

        /// <summary>
        /// Middleware leve que lê o header Accept-Language e define a cultura do thread.
        /// Padrão: pt-BR. Suporta en (qualquer variante).
        /// </summary>
        /// <param name="app">Instância do <see cref="WebApplication"/>.</param>
        private static void ConfigurarCultura(WebApplication app)
        {
            app.Use(async (context, next) =>
            {
                var acceptLanguage = context.Request.Headers.AcceptLanguage.FirstOrDefault() ?? string.Empty;

                var cultura = "pt-BR";
                if (!string.IsNullOrWhiteSpace(acceptLanguage))
                {
                    var preferida = acceptLanguage.Split(',')[0].Split(';')[0].Trim();
                    if (preferida.StartsWith("en", StringComparison.OrdinalIgnoreCase))
                        cultura = "en";
                }

                var cultureInfo = new CultureInfo(cultura);
                CultureInfo.CurrentCulture = cultureInfo;
                CultureInfo.CurrentUICulture = cultureInfo;

                await next(context);
            });
        }

        /// <summary>
        /// Adiciona os serviços customizados ao container de injeção de dependência.
        /// </summary>
        /// <param name="builder">Instância do <see cref="WebApplicationBuilder"/>.</param>
        private static void AdicionandoServicos(WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<IDiceBearApi, DiceBearApi>();
            builder.Services.AddScoped<IAvatarServico, AvatarServico>();
        }
    }
}
