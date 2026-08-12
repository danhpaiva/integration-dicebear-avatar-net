using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Text.Json.Nodes;

namespace Consumer.DiceBear.API.Helpers.ApiGatewayConfig
{
    public class ApiGatewayDocumentFilter : IDocumentFilter
    {
        private readonly IConfiguration _configuration;

        public ApiGatewayDocumentFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            // Adiciona a extensão
            swaggerDoc.AddExtension("x-amazon-apigateway-security-policy", new JsonNodeExtension("SecurityPolicy_TLS13_1_3_2025_09"));
            swaggerDoc.AddExtension("x-amazon-apigateway-endpoint-access-mode", new JsonNodeExtension("STRICT"));

            AddCors(swaggerDoc);
        }

        private void AddCors(OpenApiDocument swaggerDoc)
        {
            foreach (var path in swaggerDoc.Paths)
            {
                if (path.Value is { } pathItem && pathItem.Operations is not null && !pathItem.Operations.ContainsKey(HttpMethod.Options))
                {
                    var integration = new JsonObject
                    {
                        ["type"] = "mock",
                        ["requestTemplates"] = new JsonObject
                        {
                            ["application/json"] = "{\"statusCode\": 200}"
                        },
                        ["responses"] = new JsonObject
                        {
                            ["default"] = new JsonObject
                            {
                                ["statusCode"] = "200",
                                ["responseParameters"] = new JsonObject
                                {
                                    ["method.response.header.Access-Control-Allow-Origin"] = _configuration["CorsSettings:Origin"],
                                    ["method.response.header.Access-Control-Allow-Methods"] = $"'OPTIONS,{pathItem.Operations.First().Key}'",
                                    ["method.response.header.Access-Control-Allow-Headers"] = _configuration["CorsSettings:Headers"]
                                }
                            }
                        }
                    };

                    var headers = new OpenApiHeader
                    {
                        Description = "CORS support",
                        Schema = new OpenApiSchema { Type = JsonSchemaType.String }
                    };

                    IDictionary<string, IOpenApiHeader> responseHeaders = new Dictionary<string, IOpenApiHeader>
                    {
                        ["Access-Control-Allow-Origin"] = headers,
                        ["Access-Control-Allow-Methods"] = headers,
                        ["Access-Control-Allow-Headers"] = headers
                    };

                    var operation =
                        new OpenApiOperation
                        {
                            Tags = pathItem.Operations.First().Value.Tags,
                            Summary = "CORS support",
                            Responses = new OpenApiResponses
                            {
                                ["200"] = new OpenApiResponse
                                {
                                    Description = "CORS OK",
                                    Headers = responseHeaders,
                                    Content = new Dictionary<string, OpenApiMediaType>
                                    {
                                        ["application/json"] = new OpenApiMediaType
                                        {
                                            Schema = new OpenApiSchema { Type = JsonSchemaType.String, DynamicRef = "#/components/schemas/Empty" }
                                        }
                                    }
                                }

                            },
                        };
                    operation.AddExtension("x-amazon-apigateway-integration", new JsonObjectExtension(integration));
                    pathItem.Operations.Add(HttpMethod.Options, operation);

                }
            }
        }
    }
}
