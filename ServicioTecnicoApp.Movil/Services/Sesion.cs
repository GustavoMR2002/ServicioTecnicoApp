using ServicioTecnicoApp.Dominio;
namespace ServicioTecnicoApp.Movil.Services;
public class Sesion
{
    public UsuarioDto? Usuario { get; private set; }
    public bool EsAdministrador => Usuario?.Rol == "Administrador";
    public string BaseUrl { get; private set; } = Preferences.Default.Get("Servidor", "http://localhost:5199/");
    public string ClaveCache => $"{BaseUrl}|{Usuario?.Id}";
    public void ConfigurarServidor(string url)
    {
        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
            || !string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment)
            || (uri.Scheme != "https" && !(uri.Scheme == "http" && (uri.Host == "localhost" || uri.Host == "10.0.2.2"))))
            throw new InvalidOperationException("Usa HTTPS para la nube o http://localhost:5199/ para desarrollo por USB.");
        BaseUrl = uri.AbsoluteUri.TrimEnd('/') + "/";
        Preferences.Default.Set("Servidor", BaseUrl);
    }
    public async Task IniciarAsync(LoginRespuesta respuesta, string cuenta)
    {
        await SecureStorage.Default.SetAsync("token", respuesta.Token);
        Usuario = respuesta.Usuario;
        Preferences.Default.Set("UltimoUsuario", cuenta);
    }
    public Task<string?> TokenAsync() => SecureStorage.Default.GetAsync("token");
    public void Cerrar() { SecureStorage.Default.Remove("token"); Usuario = null; }
}
