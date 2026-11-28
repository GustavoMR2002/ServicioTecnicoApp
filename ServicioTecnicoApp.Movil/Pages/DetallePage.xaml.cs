using ServicioTecnicoApp.Movil.ViewModels;
namespace ServicioTecnicoApp.Movil.Pages;
public partial class DetallePage : ContentPage
{
    private readonly DetalleViewModel modelo;
    public DetallePage(DetalleViewModel modelo) { InitializeComponent(); this.modelo = modelo; BindingContext = modelo; }
    public void Preparar(int id, bool lectura) => modelo.Preparar(id, lectura);
    protected override async void OnAppearing() { base.OnAppearing(); await modelo.CargarCommand.ExecuteAsync(null); }
}
