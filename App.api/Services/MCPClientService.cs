
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace App.api.Services;

public class MCPClientService : IAsyncDisposable
{
    private readonly SemaphoreSlim _connectionLock = new(1, 1);

    private readonly IHttpClientFactory _httpClientFactory;

    public MCPClientService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    //OLLAMA
    private readonly string _ollamaUrl = "http://192.168.100.209:11434/v1/chat/completions";
    private readonly string _ollamaModel = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "MODELO_PENDIENTE";

    //LLM STUDIO
    private readonly string _llmApiUrl = Environment.GetEnvironmentVariable("LLM_API_URL") ?? "http://127.0.0.1:1234/v1/chat/completions";

    private readonly string _llmModel = Environment.GetEnvironmentVariable("LLM_MODEL") ?? "meta-llama-3.1-8b-instruct";

    private readonly string? _llmApiKey = Environment.GetEnvironmentVariable("LLM_API_KEY");

    private McpClient? _client;
    private IReadOnlyList<McpClientTool>? _availableTools;

    // ------------------------------------------------
    // 1. ESTABLECER CONEXIÓN
    // ------------------------------------------------

    private async Task EnsureConnectedAsync(
        CancellationToken cancellationToken)
    {
        if (_client is not null)
            return;

        await _connectionLock.WaitAsync(cancellationToken);

        try
        {
            // Comprobar de nuevo después de adquirir el bloqueo.
            if (_client is not null)
                return;

            var solutionDirectory = FindSolutionDirectory();

            var serverDirectory = Path.Combine(solutionDirectory,"App.MCPServer");

            var serverProjectPath = Path.Combine(serverDirectory,"App.MCPServer.csproj");

            if (!File.Exists(serverProjectPath))
            {
                throw new FileNotFoundException("No se encuentra el proyecto MCP Server.", serverProjectPath);
            }

            // Crear el transporte STDIO.
            var transport = new StdioClientTransport(new StdioClientTransportOptions
                {
                    Name = "App.MCPServer",
                    Command = "dotnet",
                    Arguments =
                    [
                        "run",
                        "--no-build",
                        "--no-launch-profile",
                        "--project",
                        serverProjectPath
                    ],
                    WorkingDirectory = serverDirectory,

                    // Recoger los mensajes de error del servidor.
                    StandardErrorLines = line => Console.Error.WriteLine($"[MCP SERVER] {line}")
                });

            McpClient? newClient = null;

            try
            {
                // Tiempo máximo para iniciar y conectar.
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                timeout.CancelAfter(TimeSpan.FromSeconds(60));

                newClient = await McpClient.CreateAsync(transport, cancellationToken: timeout.Token);

                // Descubrir las herramientas disponibles.
                var tools = await newClient.ListToolsAsync(cancellationToken: timeout.Token);

                _availableTools = [.. tools];
                _client = newClient;
            }
            catch (Exception ex)
            {
                if (newClient is not null)
                    await newClient.DisposeAsync();

                if (cancellationToken.IsCancellationRequested)
                    throw;

                throw new MCPServerConnectionException("No se ha podido iniciar o conectar con App.MCPServer.", ex);
            }
        }
        finally
        {
            _connectionLock.Release();
        }
    }

    // ------------------------------------------------
    // 2. LOCALIZAR LA CARPETA DE LA SOLUCIÓN
    // ------------------------------------------------

    private static string FindSolutionDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var apiDirectory = Path.Combine(directory.FullName, "App.api");

            var mcpDirectory = Path.Combine(directory.FullName, "App.MCPServer");

            if (Directory.Exists(apiDirectory) && Directory.Exists(mcpDirectory))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("No se ha encontrado la carpeta de la solución.");
    }

    // ------------------------------------------------
    // 3. OBTENER HERRAMIENTAS
    // ------------------------------------------------

    public async Task<IReadOnlyList<McpClientTool>> GetToolsAsync(CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        return _availableTools!;
    }

    // ------------------------------------------------
    // 4. EJECUTAR UNA HERRAMIENTA
    // ------------------------------------------------

    public async Task<CallToolResult> CallToolAsync(string toolName, IReadOnlyDictionary<string, object?> arguments,
        CancellationToken cancellationToken = default)
    {
        await EnsureConnectedAsync(cancellationToken);

        // Comprobar que la herramienta existe.
        if (!_availableTools!.Any(t => t.Name == toolName))
        {
            throw new ArgumentException($"La herramienta '{toolName}' no está disponible.");
        }

        return await _client!.CallToolAsync(toolName, arguments, cancellationToken: cancellationToken);
    }

    // ------------------------------------------------
    // 5. LIBERAR RECURSOS
    // ------------------------------------------------

    public async ValueTask DisposeAsync()
    {
        if (_client is not null)
            await _client.DisposeAsync();

        _connectionLock.Dispose();
    }
    
    //Convertir las herramientas en un JSON estructurado

    private JsonArray BuildLlmTools()
    {
        var tools = new JsonArray();

        foreach (var tool in _availableTools!)
        {
            tools.Add(new JsonObject
            {
                ["type"] = "function",

                ["function"] = new JsonObject
                {
                    ["name"] = tool.Name,
                    ["description"] = tool.Description,
                    ["parameters"] = JsonNode.Parse(tool.JsonSchema.GetRawText())
                }
            });
        }

        return tools;
    }

    // LLM
    public async Task<string> ChatAsync(string userMessage, CancellationToken cancellationToken = default)
    {
        // Asegurarnos de que MCP está conectado
        // y que conocemos sus herramientas.
        await EnsureConnectedAsync(cancellationToken);

        using var http = _httpClientFactory.CreateClient();
        http.Timeout = TimeSpan.FromSeconds(90);

        if (!string.IsNullOrWhiteSpace(_llmApiKey))
        {
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _llmApiKey);
        }

        // Historial de mensajes de esta petición.
        var messages = new List<JsonNode>
    {
        new JsonObject
        {
            ["role"] = "system",
            ["content"] = """
                Eres un asistente especializado en los Premios Nobel.

                Responde siempre en español.
                Utiliza las herramientas disponibles cuando necesites
                consultar, insertar, modificar o eliminar datos.

                No inventes resultados ni datos.
                Cuando ejecutes una herramienta, utiliza sus resultados
                para elaborar la respuesta final.
                Si no necesitas ninguna herramienta, responde directamente.
                """
        },
        new JsonObject
        {
            ["role"] = "user",
            ["content"] = userMessage
        }
    };

        // Preparar las herramientas MCP para el formato OpenAI.
        var llmTools = BuildLlmTools();

        // Máximo de iteraciones para evitar ciclos infinitos.
        const int maxIterations = 5;

        for (int iteration = 0; iteration < maxIterations; iteration++)
        {
            //LLMStudio
            /* /
            var requestBody = new JsonObject
            {
                ["model"] = _llmModel,
                ["temperature"] = 0,
                ["messages"] = new JsonArray(messages.Select(m => m.DeepClone()).ToArray()),
                ["tools"] = llmTools.DeepClone(),
                ["tool_choice"] = "auto"
            };
            /* */
            //Ollama
            /* */
            var requestBody = new JsonObject
            {
                ["model"] = _ollamaModel,
                ["temperature"] = 0,
                ["messages"] = new JsonArray(messages.Select(m => m.DeepClone()).ToArray()),
                ["tools"] = llmTools.DeepClone()
            };
            /* */

            using var content = new StringContent(requestBody.ToJsonString(), Encoding.UTF8, "application/json");

            using var response = await http.PostAsync(_llmApiUrl, content, cancellationToken);

            var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

            response.EnsureSuccessStatusCode();

            using var document = JsonDocument.Parse(responseText);

            var message = document.RootElement.GetProperty("choices")[0].GetProperty("message");

            // ¿El LLM solicita ejecutar herramientas?
            if (message.TryGetProperty("tool_calls", out var toolCalls) &&
                toolCalls.ValueKind == JsonValueKind.Array && toolCalls.GetArrayLength() > 0)
            {
                // Guardamos la respuesta del asistente con sus tool_calls.
                messages.Add(JsonNode.Parse(message.GetRawText())!);

                // Ejecutamos cada herramienta solicitada.
                foreach (var toolCall in toolCalls.EnumerateArray())
                {
                    var callId = toolCall.GetProperty("id").GetString() ?? throw new InvalidOperationException(
                            "El LLM no ha proporcionado el identificador de la llamada.");

                    var function = toolCall.GetProperty("function");

                    var toolName = function.GetProperty("name").GetString() ?? throw new InvalidOperationException(
                            "El LLM no ha indicado una herramienta.");

                    var argumentsJson = function.GetProperty("arguments").GetString() ?? "{}";

                    var arguments = JsonSerializer.Deserialize<Dictionary<string, object?>>(argumentsJson)
                        ?? new Dictionary<string, object?>();

                    // Ejecutar mediante el cliente MCP.
                    var result = await CallToolAsync(toolName, arguments, cancellationToken);

                    // Enviar el resultado al LLM.
                    messages.Add(new JsonObject
                    {
                        ["role"] = "tool",
                        ["tool_call_id"] = callId,
                        ["content"] = JsonSerializer.Serialize(result)
                    });
                }

                // Volver a consultar al LLM con los resultados.
                continue;
            }

            // No solicita herramientas: tenemos la respuesta final.
            if (message.TryGetProperty("content", out var finalContent) && finalContent.ValueKind == JsonValueKind.String)
            {
                return finalContent.GetString() ?? string.Empty;
            }

            throw new InvalidOperationException("El LLM no ha devuelto una respuesta textual.");
        }

        throw new InvalidOperationException("Se ha superado el máximo de iteraciones de herramientas del LLM.");
    }
}

// Excepción específica de conexión MCP.
public class MCPServerConnectionException : Exception
{
    public MCPServerConnectionException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
