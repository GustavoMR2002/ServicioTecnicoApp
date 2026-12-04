using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServicioTecnicoApp.Dominio;
using ServicioTecnicoApp.Movil.Services;
namespace ServicioTecnicoApp.Movil.ViewModels;
public partial class OrdenesViewModel : BaseViewModel
{
    private readonly ApiService api;
    private readonly CacheLocal cache;
    private List<OrdenDto> todas = [];
    public ObservableCollection<OrdenDto> Ordenes { get; } = [];
    public string[] Filtros { get; } = ["Todas", "Pendiente", "En reparación", "Finalizada", "Cancelada"];
    [ObservableProperty] private string busqueda = "";
    [ObservableProperty] private string filtro = "Todas";
    [ObservableProperty] private string resumen = "";
    [ObservableProperty] private string saludo = "";
    [ObservableProperty] private string fecha = "";
    [ObservableProperty] private bool copiaLocal;
    public bool ListaVacia => Ordenes.Count == 0;
    public bool PuedeCrear => Libre && EsAdministrador && !CopiaLocal;
    public OrdenesViewModel(ApiService api, CacheLocal cache, Sesion sesion, Navegacion nav) : base(sesion, nav)
    { this.api = api; this.cache = cache; }
    partial void OnBusquedaChanged(string value) => Filtrar();
    partial void OnFiltroChanged(string value) => Filtrar();
    partial void OnCopiaLocalChanged(bool value) { OnPropertyChanged(nameof(PuedeCrear)); NuevaCommand.NotifyCanExecuteChanged(); }
    protected override void ActualizarComandos()
    { OnPropertyChanged(nameof(PuedeCrear)); NuevaCommand.NotifyCanExecuteChanged(); }
    [RelayCommand]
    private Task CargarAsync() => EjecutarAsync(async () =>
    {
        var hora = DateTime.Now.Hour;
        Saludo = $"{(hora < 12 ? "Buenos días" : hora < 19 ? "Buenas tardes" : "Buenas noches")}, {Sesion.Usuario?.Nombre}";
        Fecha = DateTime.Now.ToString("dddd, d 'de' MMMM 'de' yyyy", CultureInfo.GetCultureInfo("es-MX"));
        try
        {
            todas = await api.GetAsync<List<OrdenDto>>("api/ordenes");
            CopiaLocal = false;
            try { await cache.GuardarAsync(Sesion.ClaveCache, todas); }
            catch (Exception) { Mensaje = "Datos actualizados. No se pudo guardar la copia local."; }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            var copia = await cache.LeerAsync(Sesion.ClaveCache);
            if (copia is null) throw;
            todas = CacheLocal.Ordenes(copia); CopiaLocal = true;
            Mensaje = $"Sin conexión al servidor. Copia de {copia.ActualizadaEn.ToLocalTime():dd/MM HH:mm}, solo consulta. Pulsa Actualizar / Reintentar.";
        }
        Resumen = $"Pendientes: {todas.Count(x => x.Estado == EstadoOrden.Pendiente)} · En reparación: {todas.Count(x => x.Estado == EstadoOrden.EnReparacion)}";
        Filtrar();
    });
    //
    private void Filtrar()
    {
        var texto = Busqueda.Trim();
        var lista = todas.Where(x => (Filtro == "Todas" || x.EstadoTexto == Filtro)
            && ($"{x.Id} {x.Cliente} {x.Equipo} {x.Tecnico}".Contains(texto, StringComparison.OrdinalIgnoreCase))).ToList();
        Ordenes.Clear(); foreach (var x in lista) Ordenes.Add(x);
        OnPropertyChanged(nameof(ListaVacia));
    }
    [RelayCommand(CanExecute = nameof(PuedeCrear))] private Task NuevaAsync() => Nav.DetalleAsync(0);
    [RelayCommand] private Task AbrirAsync(OrdenDto orden) => Nav.DetalleAsync(orden.Id, CopiaLocal);
    [RelayCommand] private Task ClientesAsync() => Nav.ClientesAsync();
    [RelayCommand] private Task EquiposAsync() => Nav.EquiposAsync();
    [RelayCommand] private Task SalirAsync() => EjecutarAsync(async () =>
    {
        Sesion.Cerrar();
        try { await cache.BorrarAsync(); } finally { Nav.Login(); }
    });
}
