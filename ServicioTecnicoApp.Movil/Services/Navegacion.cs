using Microsoft.Extensions.DependencyInjection;
using ServicioTecnicoApp.Movil.Pages;
namespace ServicioTecnicoApp.Movil.Services;
public class Navegacion(IServiceProvider servicios)
{
    private static Window Ventana => Application.Current?.Windows.FirstOrDefault()
        ?? throw new InvalidOperationException("No hay ventana activa.");
    private static INavigation Pila => Ventana.Page?.Navigation
        ?? throw new InvalidOperationException("No hay navegación activa.");
    public void Login() => Ventana.Page = new NavigationPage(servicios.GetRequiredService<LoginPage>());
    public void Inicio() => Ventana.Page = new NavigationPage(servicios.GetRequiredService<OrdenesPage>());
    public Task ClientesAsync() => Pila.PushAsync(servicios.GetRequiredService<ClientesPage>());
    public Task EquiposAsync() => Pila.PushAsync(servicios.GetRequiredService<EquiposPage>());
    public Task DetalleAsync(int id, bool soloLectura = false)
    {
        var page = servicios.GetRequiredService<DetallePage>();
        page.Preparar(id, soloLectura);
        return Pila.PushAsync(page);
    }
    public Task VolverAsync() => Pila.PopAsync();
    public Task<bool> ConfirmarAsync(string mensaje) => Ventana.Page?.DisplayAlertAsync("Confirmar", mensaje, "Sí", "No") ?? Task.FromResult(false);
}
