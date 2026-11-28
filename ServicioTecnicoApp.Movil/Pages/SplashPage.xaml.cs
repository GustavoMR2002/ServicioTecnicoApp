using ServicioTecnicoApp.Movil.Services;
namespace ServicioTecnicoApp.Movil.Pages;
public partial class SplashPage : ContentPage
{
    private readonly Navegacion nav;
    private bool iniciada;
    public SplashPage(Navegacion nav) { InitializeComponent(); this.nav = nav; }
    protected override async void OnAppearing()
    {
        base.OnAppearing(); if (iniciada) return; iniciada = true;
        await Task.Delay(1200); nav.Login();
    }
}
