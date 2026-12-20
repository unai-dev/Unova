using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Unova.Web.Services;

//Unico punto de acceso a Unova.API. Cualquier fallo llega a la interfaz como ApiException con un mensaje legible
public class ApiClient(
    IHttpClientFactory factory,
    AuthenticationStateProvider authentication,
    NavigationManager navigation,
    ILogger<ApiClient> logger)
{
    public const string HTTP_CLIENT = "Unova.API";

    public async Task<T> Get<T>(string path)
    {
        using var response = await Send(HttpMethod.Get, path, null, await CurrentToken());
        return await Read<T>(response);
    }

    public Task<List<T>> List<T>(string path) => Get<List<T>>(path);

    public async Task Post(string path, object? body = null) =>
        (await Send(HttpMethod.Post, path, body, await CurrentToken())).Dispose();

    public async Task Put(string path, object body) =>
        (await Send(HttpMethod.Put, path, body, await CurrentToken())).Dispose();

    public async Task Delete(string path) =>
        (await Send(HttpMethod.Delete, path, null, await CurrentToken())).Dispose();

    //Para el inicio de sesion y el registro, cuando todavia no hay cookie
    public async Task<T> GetWithToken<T>(string path, string? token)
    {
        using var response = await Send(HttpMethod.Get, path, null, token);
        return await Read<T>(response);
    }

    public async Task<T> PostAnonymous<T>(string path, object body)
    {
        using var response = await Send(HttpMethod.Post, path, body, null);
        return await Read<T>(response);
    }

    private async Task<string?> CurrentToken() =>
        (await authentication.GetAuthenticationStateAsync()).User.FindFirst(SessionService.TOKEN_CLAIM)?.Value;

    private async Task<HttpResponseMessage> Send(HttpMethod method, string path, object? body, string? token)
    {
        using var request = new HttpRequestMessage(method, path);
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null)
            request.Content = JsonContent.Create(body, body.GetType());

        HttpResponseMessage response;
        try
        {
            response = await factory.CreateClient(HTTP_CLIENT).SendAsync(request);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogError(ex, "No se pudo conectar con la API en {Method} {Path}", method, path);
            throw new ApiException(null, "No se puede conectar con el servidor. Comprueba que la API está en marcha y vuelve a intentarlo.");
        }

        if (response.IsSuccessStatusCode)
            return response;

        using (response)
        {
            //Token caducado o usuario dado de baja con la aplicacion abierta
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                navigation.NavigateTo("/account/expired", forceLoad: true);
                throw new ApiException(response.StatusCode, "Tu sesión ha caducado. Vuelve a iniciar sesión.");
            }

            throw new ApiException(response.StatusCode, ReadError(response.StatusCode, await response.Content.ReadAsStringAsync()));
        }
    }

    private static async Task<T> Read<T>(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<T>()
        ?? throw new ApiException(response.StatusCode, "El servidor ha devuelto una respuesta vacía.");

    //La API responde con { StatusCode, Message } o, si falla la validacion del modelo, con ProblemDetails
    public static string ReadError(HttpStatusCode status, string content)
    {
        try
        {
            using var json = JsonDocument.Parse(content);

            foreach (var property in json.RootElement.EnumerateObject())
            {
                if (property.Name.Equals("message", StringComparison.OrdinalIgnoreCase))
                    return property.Value.GetString()!;

                if (property.Name.Equals("errors", StringComparison.OrdinalIgnoreCase))
                    return string.Join(" ", property.Value.EnumerateObject()
                        .SelectMany(x => x.Value.EnumerateArray().Select(e => $"{x.Name}: {e.GetString()}.")));
            }
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException) { }

        return status switch
        {
            HttpStatusCode.Forbidden => "No tienes permisos para hacer esto.",
            HttpStatusCode.NotFound => "El elemento ya no existe. Actualiza la página.",
            _ => $"El servidor ha devuelto un error ({(int)status}). Vuelve a intentarlo.",
        };
    }
}
