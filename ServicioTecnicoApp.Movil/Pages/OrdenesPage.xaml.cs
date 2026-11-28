using ServicioTecnicoApp.Movil.ViewModels;
namespace ServicioTecnicoApp.Movil.Pages;
public partial class OrdenesPage : ContentPage
{
    private readonly OrdenesViewModel modelo;
    public OrdenesPage(OrdenesViewModel modelo) { InitializeComponent(); this.modelo = modelo; BindingContext = modelo; }
    
    protected override async void OnAppearing() { base.OnAppearing(); await modelo.CargarCommand.ExecuteAsync(null); }
}
