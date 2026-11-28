using Microsoft.Extensions.Logging;
using ServicioTecnicoApp.Movil.Services;
using ServicioTecnicoApp.Movil.ViewModels;
using ServicioTecnicoApp.Movil.Pages;
namespace ServicioTecnicoApp.Movil;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton<Sesion>();
        builder.Services.AddSingleton<CacheLocal>();
        builder.Services.AddSingleton<Navegacion>();
        builder.Services.AddHttpClient<ApiService>(c => c.Timeout = TimeSpan.FromSeconds(20));
        builder.Services.AddTransient<SplashPage>();
        builder.Services.AddTransient<LoginViewModel>(); builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<OrdenesViewModel>(); builder.Services.AddTransient<OrdenesPage>();
        builder.Services.AddTransient<DetalleViewModel>(); builder.Services.AddTransient<DetallePage>();
        builder.Services.AddTransient<ClientesViewModel>(); builder.Services.AddTransient<ClientesPage>();
        builder.Services.AddTransient<EquiposViewModel>(); builder.Services.AddTransient<EquiposPage>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
