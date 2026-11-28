using ServicioTecnicoApp.Movil.ViewModels;
namespace ServicioTecnicoApp.Movil.Pages;
public partial class ClientesPage : ContentPage
{
    private readonly ClientesViewModel modelo;
    public ClientesPage(ClientesViewModel modelo) { InitializeComponent(); this.modelo = modelo; BindingContext = modelo; }
    
    protected override async void OnAppearing() { base.OnAppearing(); await modelo.CargarCommand.ExecuteAsync(null); }
}
