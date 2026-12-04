using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ServicioTecnicoApp.Dominio;
using ServicioTecnicoApp.Movil.Services;
namespace ServicioTecnicoApp.Movil.ViewModels;
public partial class DetalleViewModel : BaseViewModel
{
    private readonly ApiService api;
    private readonly CacheLocal cache;
    private int id;
    private bool soloLectura;
    [ObservableProperty] private OrdenDto? orden;
    [ObservableProperty] private List<EquipoDto> equipos = [];
    [ObservableProperty] private List<UsuarioDto> tecnicos = [];
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private EquipoDto? equipo;
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private UsuarioDto? tecnico;
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(GuardarCommand))] private string falla = "";
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(FinalizarCommand))] private string diagnostico = "";
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(FinalizarCommand))] private string solucion = "";
    [ObservableProperty] [NotifyCanExecuteChangedFor(nameof(CancelarCommand))] private string motivo = "";
    public bool EsNueva => id == 0;
    public bool Existe => Orden is not null;
    public bool PuedeEditar => Libre && !soloLectura && EsAdministrador && (EsNueva || Orden?.Estado == EstadoOrden.Pendiente);
    public bool PuedeAvanzar => Libre && !soloLectura && Orden?.Estado is EstadoOrden.Pendiente or EstadoOrden.EnReparacion;
    public bool PuedeDiagnosticar => Libre && !soloLectura && Orden?.Estado == EstadoOrden.EnReparacion;
    public string Titulo => EsNueva ? "Nueva orden" : $"Orden #{id}";
    public DetalleViewModel(ApiService api, CacheLocal cache, Sesion sesion, Navegacion nav) : base(sesion, nav)
    { this.api = api; this.cache = cache; }
    public void Preparar(int valor, bool lectura) { id = valor; soloLectura = lectura; OnPropertyChanged(nameof(Titulo)); }
    partial void OnOrdenChanged(OrdenDto? value) => ActualizarComandos();
    protected override void ActualizarComandos()
    {
        foreach (var propiedad in new[] { nameof(PuedeEditar), nameof(PuedeAvanzar), nameof(PuedeDiagnosticar), nameof(EsNueva), nameof(Existe) }) OnPropertyChanged(propiedad);
        GuardarCommand.NotifyCanExecuteChanged(); IniciarCommand.NotifyCanExecuteChanged();
        GuardarAvanceCommand.NotifyCanExecuteChanged(); FinalizarCommand.NotifyCanExecuteChanged();
        CancelarCommand.NotifyCanExecuteChanged(); EliminarCommand.NotifyCanExecuteChanged();
    }
    [RelayCommand] private Task CargarAsync() => EjecutarAsync(async () =>
    {
        if (!EsNueva)
        {
            if (soloLectura)
            {
                var copia = await cache.LeerAsync(Sesion.ClaveCache);
                Orden = copia is null ? null : CacheLocal.Ordenes(copia).FirstOrDefault(x => x.Id == id);
                Mensaje = "Copia local. Solo consulta; vuelve al listado y actualiza para editar.";
            }
            else Orden = await api.GetAsync<OrdenDto>($"api/ordenes/{id}");
            if (Orden is null) throw new InvalidOperationException("No se encontró la orden.");
            Falla = Orden.Falla; Diagnostico = Orden.Diagnostico; Solucion = Orden.Solucion; Motivo = Orden.MotivoCancelacion;
        }
        if (EsAdministrador && !soloLectura && (EsNueva || Orden?.Estado == EstadoOrden.Pendiente))
        {
            Equipos = await api.GetAsync<List<EquipoDto>>("api/equipos");
            Tecnicos = await api.GetAsync<List<UsuarioDto>>("api/usuarios/tecnicos");
            Equipo = Equipos.FirstOrDefault(x => x.Id == Orden?.EquipoId);
            Tecnico = Tecnicos.FirstOrDefault(x => x.Id == Orden?.TecnicoId);
        }
    });
    private bool PuedeGuardar() => PuedeEditar && Equipo is not null && Tecnico is not null && ReglasOrden.TextoValido(Falla, 10);
    private bool PuedeIniciar() => PuedeAvanzar && Orden?.Estado == EstadoOrden.Pendiente;
    private bool PuedeGuardarAvance() => PuedeDiagnosticar;
    // PuedeFinalizar
    private bool PuedeFinalizar() => PuedeDiagnosticar && ReglasOrden.TextoValido(Diagnostico, 10) && ReglasOrden.TextoValido(Solucion, 10);
    private bool PuedeCancelar() => PuedeAvanzar && EsAdministrador && ReglasOrden.TextoValido(Motivo, 10);
    private bool PuedeEliminar() => PuedeEditar && !EsNueva;
    [RelayCommand(CanExecute = nameof(PuedeGuardar))] private Task GuardarAsync() => EjecutarAsync(async () =>
    {
        if (Equipo is null || Tecnico is null) return;
        var dato = new OrdenSolicitud(Equipo.Id, Tecnico.Id, Falla, Orden?.Version ?? 0);
        if (EsNueva) await api.PostAsync<OrdenDto>("api/ordenes", dato);
        else await api.PutAsync<OrdenDto>($"api/ordenes/{id}", dato);
        await cache.BorrarAsync(); await Nav.VolverAsync();
    });
    [RelayCommand(CanExecute = nameof(PuedeIniciar))] private Task IniciarAsync() => CambiarAsync(EstadoOrden.EnReparacion);
    [RelayCommand(CanExecute = nameof(PuedeGuardarAvance))] private Task GuardarAvanceAsync() => CambiarAsync(EstadoOrden.EnReparacion);
    [RelayCommand(CanExecute = nameof(PuedeFinalizar))] private Task FinalizarAsync() => CambiarAsync(EstadoOrden.Finalizada);
    [RelayCommand(CanExecute = nameof(PuedeCancelar))] private Task CancelarAsync() => CambiarAsync(EstadoOrden.Cancelada);
    private Task CambiarAsync(EstadoOrden estado) => EjecutarAsync(async () =>
    {
        if (Orden is null) return;
        if (estado is EstadoOrden.Finalizada or EstadoOrden.Cancelada
            && !await Nav.ConfirmarAsync("Esta orden quedará cerrada y no podrá editarse. ¿Continuar?")) return;
        var dato = new AvanceSolicitud(estado, Diagnostico, Solucion, Motivo, Orden.Version);
        var error = ReglasOrden.ValidarAvance(Orden.Estado, dato, EsAdministrador);
        if (error is not null) { Mensaje = error; return; }
        Orden = await api.PutAsync<OrdenDto>($"api/ordenes/{id}/avance", dato);
        await cache.BorrarAsync(); Mensaje = "Cambio guardado correctamente.";
    });
    [RelayCommand(CanExecute = nameof(PuedeEliminar))] private Task EliminarAsync() => EjecutarAsync(async () =>
    {
        if (Orden is null || !await Nav.ConfirmarAsync("¿Eliminar esta orden pendiente?")) return;
        await api.DeleteAsync($"api/ordenes/{id}?version={Orden.Version}");
        await cache.BorrarAsync(); await Nav.VolverAsync();
    });
}
