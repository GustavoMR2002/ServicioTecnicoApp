using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServicioTecnicoApp.Dominio;
using ServicioTecnicoApp.Movil.Services;
namespace ServicioTecnicoApp.Movil.ViewModels;
public partial class LoginViewModel : BaseViewModel
{
    private readonly ApiService api;
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(EntrarCommand))] private string usuario = Preferences.Default.Get("UltimoUsuario", "");
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(EntrarCommand))] private string clave = "";
    [ObservableProperty] private string servidor;
    public LoginViewModel(ApiService api, Sesion sesion, Navegacion nav) : base(sesion, nav)
    { this.api = api; servidor = sesion.BaseUrl; }
    private bool PuedeEntrar() => Libre && !string.IsNullOrWhiteSpace(Usuario) && !string.IsNullOrEmpty(Clave);
    protected override void ActualizarComandos() => EntrarCommand.NotifyCanExecuteChanged();
    [RelayCommand(CanExecute = nameof(PuedeEntrar))]
    //
    private Task EntrarAsync() => EjecutarAsync(async () =>
    {
        Sesion.ConfigurarServidor(Servidor);
        Sesion.Cerrar();
        var respuesta = await api.PostAsync<LoginRespuesta>("api/auth/login", new LoginSolicitud(Usuario, Clave), false);
        await Sesion.IniciarAsync(respuesta, Usuario.Trim());
        Clave = "";
        Nav.Inicio();
    });
}
