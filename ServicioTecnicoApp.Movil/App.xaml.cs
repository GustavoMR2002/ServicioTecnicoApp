using ServicioTecnicoApp.Movil.Pages;
namespace ServicioTecnicoApp.Movil;
public partial class App : Application
{
    private readonly SplashPage inicio;
    public App(SplashPage inicio) { InitializeComponent(); this.inicio = inicio; UserAppTheme = AppTheme.Light; }
    protected override Window CreateWindow(IActivationState? activationState) => new(inicio);
}
