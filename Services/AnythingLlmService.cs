using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using RagMauiApp.Models;

namespace RagMauiApp.Services;

public class AnythingLlmService : IAnythingLlmService
{
    private readonly HttpClient _http;
    private readonly ISettingsService _settings;

    public AnythingLlmService(HttpClient http, ISettingsService settings)
    {
        _http = http;
        _settings = settings;
    }

    // Método auxiliar para crear las peticiones con la URL y el Token actualizados
    private HttpRequestMessage CreateRequest(HttpMethod method, string endpoint)
    {
        // Concatenamos la URL base guardada en settings con el endpoint
        var url = $"{_settings.AnythingLlmUrl.TrimEnd('/')}{endpoint}";
        var request = new HttpRequestMessage(method, url);

        // Añadimos el token a esta petición específica
        if (!string.IsNullOrEmpty(_settings.ApiKey))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
        }

        return request;
    }

    public async Task<List<Workspace>> GetWorkspacesAsync()
    {
        var request = CreateRequest(HttpMethod.Get, "/api/v1/workspaces");
        var resp = await _http.SendAsync(request);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
        var list = new List<Workspace>();
        if (json.TryGetProperty("workspaces", out var arr))
            foreach (var w in arr.EnumerateArray())
                list.Add(new Workspace
                {
                    Slug = w.GetProperty("slug").GetString() ?? "",
                    Name = w.GetProperty("name").GetString() ?? "",
                    SystemPrompt = w.TryGetProperty("openAiPrompt", out var p) ? p.GetString() : null
                });
        return list;
    }

    public async Task<Workspace?> CreateWorkspaceAsync(string name)
    {
        var request = CreateRequest(HttpMethod.Post, "/api/v1/workspace/new");
        var body = JsonSerializer.Serialize(new { name });
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");

        var resp = await _http.SendAsync(request);
        if (!resp.IsSuccessStatusCode) return null;

        var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
        if (json.TryGetProperty("workspace", out var w))
            return new Workspace
            {
                Slug = w.GetProperty("slug").GetString() ?? "",
                Name = w.GetProperty("name").GetString() ?? ""
            };
        return null;
    }

    public async Task<bool> DeleteWorkspaceAsync(string slug)
    {
        var request = CreateRequest(HttpMethod.Delete, $"/api/v1/workspace/{slug}");
        var resp = await _http.SendAsync(request);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateWorkspaceAsync(string slug, string name, string? systemPrompt)
    {
        var request = CreateRequest(HttpMethod.Post, $"/api/v1/workspace/{slug}/update");
        var body = JsonSerializer.Serialize(new { name, openAiPrompt = systemPrompt });
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");

        var resp = await _http.SendAsync(request);
        return resp.IsSuccessStatusCode;
    }


    // public async Task<bool> UploadDocumentAsync(string filePath, string workspaceSlug)
    // {
    //     try
    //     {
    //         using var form = new MultipartFormDataContent();
    //         var fileBytes = await File.ReadAllBytesAsync(filePath);
    //
    //         var fileContent = new ByteArrayContent(fileBytes);
    //         fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
    //         form.Add(fileContent, "file", Path.GetFileName(filePath));
    //
    //         var request = CreateRequest(HttpMethod.Post, "/api/v1/document/upload");
    //         request.Content = form;
    //
    //         var uploadResp = await _http.SendAsync(request);
    //         var jsonString = await uploadResp.Content.ReadAsStringAsync();
    //
    //         if (!uploadResp.IsSuccessStatusCode)
    //         {
    //             throw new Exception($"Error del servidor ({(int)uploadResp.StatusCode}): {jsonString}");
    //         }
    //
    //         string? docLocation = null;
    //
    //         using (var doc = JsonDocument.Parse(jsonString))
    //         {
    //             var root = doc.RootElement;
    //
    //             if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
    //             {
    //                 var firstDoc = root[0];
    //                 if (firstDoc.TryGetProperty("location", out var locProp))
    //                 {
    //                     docLocation = locProp.GetString();
    //                 }
    //             }
    //             else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("documents", out var docsArray))
    //             {
    //                 if (docsArray.ValueKind == JsonValueKind.Array && docsArray.GetArrayLength() > 0)
    //                 {
    //                     var firstDoc = docsArray[0];
    //                     if (firstDoc.TryGetProperty("location", out var locProp))
    //                     {
    //                         docLocation = locProp.GetString();
    //                     }
    //                 }
    //             }
    //         }
    //
    //         if (string.IsNullOrEmpty(docLocation))
    //         {
    //             throw new Exception("El servidor devolvió éxito pero no se encontró 'location' en el JSON: " +
    //                                 jsonString);
    //         }
    //
    //         return await MoveDocumentToWorkspaceAsync(docLocation, workspaceSlug);
    //     }
    //     catch (Exception ex)
    //     {
    //         throw new Exception($"Fallo al subir: {ex.Message}");
    //     }
    // }


    public async Task<bool> UpdateEmbeddingsAsync(string workspaceSlug)
    {
        var docs = await GetWorkspaceDocumentsAsync(workspaceSlug);
        var adds = docs.Where(d => d.Location != null).Select(d => d.Location!).ToArray();
        var body = JsonSerializer.Serialize(new { adds });

        var request = CreateRequest(HttpMethod.Post, $"/api/v1/workspace/{workspaceSlug}/update-embeddings");
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");

        var resp = await _http.SendAsync(request);
        return resp.IsSuccessStatusCode;
    }

    public async Task<RagResponse> ChatAsync(string workspaceSlug, string message, string mode,
        string? sessionId = null)
    {
        var payload = new { message, mode, sessionId };
        var body = JsonSerializer.Serialize(payload);

        var request = CreateRequest(HttpMethod.Post, $"/api/v1/workspace/{workspaceSlug}/chat");
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");

        var resp = await _http.SendAsync(request);
        if (!resp.IsSuccessStatusCode)
            return new RagResponse { Error = $"HTTP {(int)resp.StatusCode}: {resp.ReasonPhrase}" };

        var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
        var text = json.TryGetProperty("textResponse", out var t) ? t.GetString() ?? "" : "";
        var sources = new List<SourceChunk>();

        if (json.TryGetProperty("sources", out var srcs))
            foreach (var s in srcs.EnumerateArray())
                sources.Add(new SourceChunk
                {
                    DocumentName = s.TryGetProperty("title", out var title) ? title.GetString() ?? "" : "",
                    Text = s.TryGetProperty("text", out var tx) ? tx.GetString() ?? "" : "",
                    Score = s.TryGetProperty("score", out var sc) ? sc.GetDouble() : 0,
                    Position = s.TryGetProperty("chunkSource", out var cs) ? cs.GetString() : null
                });

        return new RagResponse { TextResponse = text, Sources = sources };
    }

    public async Task<List<Document>> GetWorkspaceDocumentsAsync(string workspaceSlug)
    {
        var request = CreateRequest(HttpMethod.Get, $"/api/v1/workspace/{workspaceSlug}");
        var resp = await _http.SendAsync(request);
        resp.EnsureSuccessStatusCode();

        var jsonString = await resp.Content.ReadAsStringAsync();
        var list = new List<Document>();

        using (var doc = JsonDocument.Parse(jsonString))
        {
            var root = doc.RootElement;
        
            if (root.TryGetProperty("workspace", out var wsObj))
            {
                if (wsObj.ValueKind == JsonValueKind.Array && wsObj.GetArrayLength() > 0)
                {
                    var firstWs = wsObj[0];
                    if (firstWs.TryGetProperty("documents", out var docsArray) && docsArray.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var d in docsArray.EnumerateArray())
                        {
                            AddDocumentToList(d, list, workspaceSlug); 
                        }
                    }
                }
            }
        
            if (list.Count == 0 && root.TryGetProperty("documents", out var docsRoot) && docsRoot.ValueKind == JsonValueKind.Array)
            {
                foreach (var d in docsRoot.EnumerateArray())
                {
                    AddDocumentToList(d, list, workspaceSlug);
                }
            }
        }
        return list;
    }


    public async Task<List<Document>> GetDocumentsAsync()
    {
        var request = CreateRequest(HttpMethod.Get, "/api/v1/documents");
        var resp = await _http.SendAsync(request);
        resp.EnsureSuccessStatusCode();

        var jsonString = await resp.Content.ReadAsStringAsync();
        var list = new List<Document>();

        using (var doc = JsonDocument.Parse(jsonString))
        {
            var root = doc.RootElement;

            // Formato principal: { "localFiles": { "items": [ { ... } ] } }
            if (root.TryGetProperty("localFiles", out var lf) && lf.TryGetProperty("items", out var items) &&
                items.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in items.EnumerateArray())
                {
                    // Dentro de "items" suele venir organizado por carpetas: { "name": "carpeta", "items": [...] }
                    if (item.TryGetProperty("items", out var subItems) && subItems.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var subItem in subItems.EnumerateArray())
                        {
                            AddDocumentToList(subItem, list, "Global");
                        }
                    }
                    else
                    {
                        AddDocumentToList(item, list, "Global");
                    }
                }
            }
            else if (root.ValueKind == JsonValueKind.Array) // Por si acaso devuelve un array simple
            {
                foreach (var d in root.EnumerateArray()) AddDocumentToList(d, list, "Global");
            }
        }

        return list;
    }

    private void AddDocumentToList(JsonElement d, List<Document> list, string workspaceSlug)
    {
        string id = d.TryGetProperty("docId", out var did)
            ? did.GetString() ?? ""
            : (d.TryGetProperty("id", out var idProp) ? idProp.GetString() ?? "" : Guid.NewGuid().ToString());

        string name = d.TryGetProperty("title", out var titleProp)
            ? titleProp.GetString() ?? ""
            : (d.TryGetProperty("name", out var nProp) ? nProp.GetString() ?? "Documento": "Documento");

        string? location = null;

        if (d.TryGetProperty("location", out var loc) && loc.ValueKind == JsonValueKind.String)
            location = loc.GetString();
        else if (d.TryGetProperty("docpath", out var docPath) && docPath.ValueKind == JsonValueKind.String)
            location = docPath.GetString();

        if (string.IsNullOrEmpty(location))
        {
            if (d.TryGetProperty("name", out var fileNameOnDisk) && fileNameOnDisk.ValueKind == JsonValueKind.String)
            {
                var fname = fileNameOnDisk.GetString();
                if (fname != null && fname.EndsWith(".json"))
                {
                    // Reconstruimos la ruta: carpeta + nombreDeArchivo
                    location = $"custom-documents/{fname}";
                }
            }
        }

        if (string.IsNullOrEmpty(location)) location = name;

        string finalWorkspace = workspaceSlug;
        if (string.IsNullOrEmpty(finalWorkspace) || finalWorkspace == "Global")
        {
            if (d.TryGetProperty("workspaceId", out var wsId) && wsId.ValueKind != JsonValueKind.Null)
                finalWorkspace = wsId.GetString() ?? "Global";
        }

        if (!string.IsNullOrEmpty(name))
        {
            list.Add(new Document
            {
                Id = id,
                Name = name, 
                WorkspaceSlug = finalWorkspace,
                Location = location 
            });
        }
    }


    public async Task<bool> MoveDocumentToWorkspaceAsync(string documentLocation, string targetWorkspaceSlug)
    {
        try
        {
            var payload = new
            {
                adds = new[] { documentLocation },
                deletes = Array.Empty<string>()
            };

            var body = JsonSerializer.Serialize(payload);
            var request = CreateRequest(HttpMethod.Post, $"/api/v1/workspace/{targetWorkspaceSlug}/update-embeddings");
            request.Content = new StringContent(body, Encoding.UTF8, "application/json");

            var resp = await _http.SendAsync(request);

            if (!resp.IsSuccessStatusCode)
            {
                var errorContent = await resp.Content.ReadAsStringAsync();
                throw new Exception($"Error del servidor ({(int)resp.StatusCode}): {errorContent}");
            }

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Fallo al mover a '{targetWorkspaceSlug}': {ex.Message}");
        }
    }


// public async Task<bool> DeleteDocumentAsync(string documentLocation)
// {
//     try
//     {
//         var baseUrl = _settings.AnythingLlmUrl.TrimEnd('/');
//         
//         var payload = new 
//         { 
//             adds = Array.Empty<string>(),
//             deletes = new[] { documentLocation } 
//         };
//         
//         var jsonBody = JsonSerializer.Serialize(payload);
//         
//         var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/workspace/global/update-embeddings")
//         {
//             Content = new StringContent(jsonBody, Encoding.UTF8, "application/json")
//         };
//         request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
//         
//         var resp1 = await _http.SendAsync(request);
//
//         var request2 = new HttpRequestMessage(HttpMethod.Delete, $"{baseUrl}/api/v1/system/remove-documents")
//         {
//             Content = new StringContent(JsonSerializer.Serialize(new { names = new[] { documentLocation } }), Encoding.UTF8, "application/json")
//         };
//         request2.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
//         var resp2 = await _http.SendAsync(request2);
//
//         string folder = "custom-documents";
//         string filename = documentLocation;
//         if (documentLocation.Contains('/'))
//         {
//             var parts = documentLocation.Split('/');
//             folder = parts[0];
//             filename = parts[1];
//             
//             var request3 = new HttpRequestMessage(HttpMethod.Delete, $"{baseUrl}/api/v1/document/folder/{folder}")
//             {
//                 Content = new StringContent(JsonSerializer.Serialize(new { file = filename }), Encoding.UTF8, "application/json")
//             };
//             request3.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
//             await _http.SendAsync(request3);
//         }
//
//         return true;
//     }
//     catch (Exception ex)
//     {
//         throw new Exception($"Fallo al eliminar: {ex.Message}");
//     }
// }

    public async Task<bool> UploadDocumentAsync(string filePath, string workspaceSlug)
    {
        try
        {
            using var form = new MultipartFormDataContent();
            var fileBytes = await File.ReadAllBytesAsync(filePath);

            var fileContent = new ByteArrayContent(fileBytes);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            form.Add(fileContent, "file", Path.GetFileName(filePath));

            var request = CreateRequest(HttpMethod.Post, "/api/v1/document/upload");
            request.Content = form;

            // Mandamos el archivo al Global
            var uploadResp = await _http.SendAsync(request);
            var jsonString = await uploadResp.Content.ReadAsStringAsync();

            if (!uploadResp.IsSuccessStatusCode)
                throw new Exception($"Error de subida: {jsonString}");

            string? docLocation = null;

            // Extraemos la ubicación (location) de la respuesta
            using (var doc = JsonDocument.Parse(jsonString))
            {
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
                {
                    if (root[0].TryGetProperty("location", out var loc)) docLocation = loc.GetString();
                }
                else if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("documents", out var docs) &&
                         docs.GetArrayLength() > 0)
                {
                    if (docs[0].TryGetProperty("location", out var loc)) docLocation = loc.GetString();
                }
            }

            if (string.IsNullOrEmpty(docLocation)) return false;

            // AHORA SÍ: Lo asignamos explícitamente al workspace que elegiste en el Picker
            return await MoveDocumentToWorkspaceAsync(docLocation, workspaceSlug);
        }
        catch (Exception ex)
        {
            throw new Exception($"Fallo al subir: {ex.Message}");
        }
    }

    public async Task<bool> DeleteDocumentAsync(string documentLocation)
    {
        try
        {
            var baseUrl = _settings.AnythingLlmUrl.TrimEnd('/');

            // 1. Quitarlo del Workspace (Desvinculación del Embedding Global)
            var removeEmbedRequest =
                new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/v1/workspace/global/update-embeddings")
                {
                    Content = new StringContent(
                        JsonSerializer.Serialize(new
                            { deletes = new[] { documentLocation }, adds = Array.Empty<string>() }), Encoding.UTF8,
                        "application/json")
                };
            removeEmbedRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
            await _http.SendAsync(
                removeEmbedRequest); // No comprobamos errores aquí, ya que a veces da fallo si no estaba en global

            // 2. Borrado Físico (El método que realmente vacía el disco duro)
            // Generalmente documentLocation viene como "custom-documents/mi_archivo.pdf-1234-uuid.json"
            string folderName = "custom-documents";
            string fileName = documentLocation;

            if (documentLocation.Contains('/'))
            {
                var parts = documentLocation.Split('/');
                folderName = parts[0];
                fileName = string.Join("/", parts.Skip(1));
            }

            // METODO A: Endpoint específico de carpeta (Recomendado en v1.5+)
            var requestDir = new HttpRequestMessage(HttpMethod.Delete, $"{baseUrl}/api/v1/document/folder/{folderName}")
            {
                // Ojo: En algunos casos espera "file" o "name" en el JSON
                Content = new StringContent(JsonSerializer.Serialize(new { file = fileName }), Encoding.UTF8,
                    "application/json")
            };
            requestDir.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
            var respA = await _http.SendAsync(requestDir);

            if (!respA.IsSuccessStatusCode)
            {
                // METODO B: Fallback al endpoint de sistema (para versiones antiguas o setups específicos)
                var requestSys = new HttpRequestMessage(HttpMethod.Delete, $"{baseUrl}/api/v1/system/remove-documents")
                {
                    Content = new StringContent(JsonSerializer.Serialize(new { names = new[] { documentLocation } }),
                        Encoding.UTF8, "application/json")
                };
                requestSys.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiKey);
                await _http.SendAsync(requestSys);
            }

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Fallo crítico al eliminar de la API: {ex.Message}");
        }
    }
}