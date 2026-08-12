using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;

namespace Consumer.DiceBear.API.Helpers.ApiGatewayConfig
{
    public class ApiGatewayConfig
    {
        public string Type { get; set; } = "http_proxy";
        public required string Uri { get; set; }
        public required string IntegrationTarget { get; set; }
        public required string ConnectionType { get; set; }
        public required string ConnectionId { get; set; }
    }

    public class ApiGatewayIntegrationFilter : IOperationFilter
    {
        private readonly IOptions<ApiGatewayConfig> _config;

        public ApiGatewayIntegrationFilter(IOptions<ApiGatewayConfig> config)
        {
            _config = config;
        }


        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var config = _config.Value;
            // Cria o objeto de integração
            var integration = new JsonObject
            {
                ["type"] = config.Type,
                ["httpMethod"] = context.ApiDescription.HttpMethod,
                ["uri"] = BuildLambdaUri(context, config.Uri),
                ["integrationTarget"] = config.IntegrationTarget,
                ["connectionType"] = config.ConnectionType,
                ["connectionId"] = config.ConnectionId
            };

            // Adiciona responses
            integration["responses"] = new JsonObject
            {
                ["default"] = new JsonObject
                {
                    ["statusCode"] = "200"
                }
            };

            // Adiciona a extensão
            operation.AddExtension("x-amazon-apigateway-integration", new JsonObjectExtension(integration));
        }

        private string BuildLambdaUri(OperationFilterContext context, string uri)
        {
            var route = context.ApiDescription.RelativePath?.ToLower() ?? "default";

            return $"{uri}{route}";
        }
    }

    // Implementação simples da interface IOpenApiExtension
    public class JsonObjectExtension : IOpenApiExtension
    {
        private readonly JsonObject _jsonObject;

        public JsonObjectExtension(JsonObject jsonObject)
        {
            _jsonObject = jsonObject;
        }

        public void Write(IOpenApiWriter writer, OpenApiSpecVersion specVersion)
        {
            writer.WriteStartObject();

            foreach (var property in _jsonObject)
            {
                writer.WritePropertyName(property.Key);
                WriteJsonValue(writer, property.Value);
            }

            writer.WriteEndObject();
        }

        private void WriteJsonValue(IOpenApiWriter writer, JsonNode? node)
        {
            switch (node)
            {
                case JsonObject obj:
                    writer.WriteStartObject();
                    foreach (var prop in obj)
                    {
                        writer.WritePropertyName(prop.Key);
                        WriteJsonValue(writer, prop.Value);
                    }
                    writer.WriteEndObject();
                    break;

                case JsonArray array:
                    writer.WriteStartArray();
                    foreach (var item in array)
                    {
                        WriteJsonValue(writer, item);
                    }
                    writer.WriteEndArray();
                    break;

                case JsonValue value:
                    if (value.TryGetValue<string>(out var stringValue))
                        writer.WriteValue(stringValue);
                    else if (value.TryGetValue<bool>(out var boolValue))
                        writer.WriteValue(boolValue);
                    else if (value.TryGetValue<int>(out var intValue))
                        writer.WriteValue(intValue);
                    else if (value.TryGetValue<double>(out var doubleValue))
                        writer.WriteValue(doubleValue);
                    else
                        writer.WriteValue(value.ToString());
                    break;

                default:
                    writer.WriteValue(node?.ToString() ?? string.Empty);
                    break;
            }
        }
    }
}