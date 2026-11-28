using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
namespace ServicioTecnicoApp.Movil.Services;
public class ApiException(HttpStatusCode codigo, string mensaje) : Exception(mensaje)
{
    public HttpStatusCode Codigo { get; } = codigo;
}
public class ApiService(HttpClient http, Sesion sesion)
{
    public async Task<T> GetAsync<T>(string ruta) => await EnviarAsync<T>(HttpMethod.Get, ruta);
    public async Task<T> PostAsync<T>(string ruta, object dato, bool autenticado = true)
        => await EnviarAsync<T>(HttpMethod.Post, ruta, dato, autenticado);
    public async Task<T> PutAsync<T>(string ruta, object dato) => await EnviarAsync<T>(HttpMethod.Put, ruta, dato);
    public async Task DeleteAsync(string ruta) => await EnviarAsync<object?>(HttpMethod.Delete, ruta);
    private async Task<T> EnviarAsync<T>(HttpMethod metodo, string ruta, object? dato = null, bool autenticado = true)
    {
        using var request = new HttpRequestMessage(metodo, new Uri(new Uri(sesion.BaseUrl), ruta));
        if (dato is not null) request.Content = JsonContent.Create(dato);
        if (autenticado)
        {
            var token = await sesion.TokenAsync();
            if (string.IsNullOrEmpty(token)) throw new ApiException(HttpStatusCode.Unauthorized, "Inicia sesión nuevamente.");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        using var response = await http.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var mensaje = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => autenticado ? "La sesión venció. Vuelve a iniciar sesión." : "Usuario o contraseña incorrectos.",
                HttpStatusCode.Forbidden => "Tu usuario no tiene permiso para esta acción.",
                HttpStatusCode.NotFound => "El registro no existe o no tienes acceso.",
                HttpStatusCode.TooManyRequests => "Demasiados intentos. Espera un minuto.",
                _ => "El servidor no pudo completar la operación."
            };
            if (response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Conflict)
            {
                try
                {
                    var json = await response.Content.ReadFromJsonAsync<JsonElement>();
                    if (json.TryGetProperty("mensaje", out var valor)) mensaje = valor.GetString() ?? mensaje;
                }
                catch (JsonException) { }
            }
            throw new ApiException(response.StatusCode, mensaje);
        }
        if (response.StatusCode == HttpStatusCode.NoContent) return JsonSerializer.Deserialize<T>("{}") ?? throw new InvalidOperationException("Respuesta sin contenido.");
        return await response.Content.ReadFromJsonAsync<T>() ?? throw new InvalidOperationException("El servidor devolvió una respuesta vacía.");
    }
}
