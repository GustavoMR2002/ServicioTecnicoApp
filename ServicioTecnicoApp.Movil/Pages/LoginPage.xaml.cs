using ServicioTecnicoApp.Movil.ViewModels;
namespace ServicioTecnicoApp.Movil.Pages;
public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel modelo;
    public LoginPage(LoginViewModel modelo) { InitializeComponent(); this.modelo = modelo; BindingContext = modelo; }
    
    
}
