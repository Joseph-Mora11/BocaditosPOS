using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BakeryPOS.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private object paginaActual;

    [ObservableProperty]
    private string seccionActiva = "Inicio";

    private readonly IAuthService authService;
    private readonly InicioViewModel inicioViewModel;
    private readonly PuntoVentaViewModel puntoVentaViewModel;
    private readonly InsumosViewModel insumosViewModel;
    private readonly ProductosViewModel productosViewModel;
    private readonly CorteCajaViewModel corteCajaViewModel;
    private readonly UsuariosViewModel usuariosViewModel;

    public Usuario UsuarioActual { get; }
    public bool EsAdministrador => UsuarioActual.Rol == RolUsuario.Administrador;
    public string NombreRol => EsAdministrador ? "Administrador" : "Cajero";
    public string TituloSeccion => SeccionActiva switch
    {
        "Ventas" => "Punto de Venta",
        "Inventario" => "Inventario",
        "Productos/Recetas" => "Productos y Recetas",
        "Cortes" => "Cortes de Caja",
        _ => SeccionActiva
    };
    public bool EsInicioActivo => SeccionActiva == "Inicio";
    public bool EsVentasActivo => SeccionActiva == "Ventas";
    public bool EsInventarioActivo => SeccionActiva == "Inventario";
    public bool EsProductosActivo => SeccionActiva == "Productos/Recetas";
    public bool EsUsuariosActivo => SeccionActiva == "Usuarios";
    public bool EsCortesActivo => SeccionActiva == "Cortes";

    public event Action? CerrarSesionSolicitado;

    public MainViewModel(
        IAuthService authService,
        InicioViewModel inicioViewModel,
        PuntoVentaViewModel puntoVentaViewModel,
        InsumosViewModel insumosViewModel,
        ProductosViewModel productosViewModel,
        CorteCajaViewModel corteCajaViewModel,
        UsuariosViewModel usuariosViewModel)
    {
        this.authService = authService;
        this.inicioViewModel = inicioViewModel;
        this.usuariosViewModel = usuariosViewModel;
        UsuarioActual = authService.UsuarioActual
            ?? throw new InvalidOperationException("No hay una sesión de usuario activa.");
        this.puntoVentaViewModel = puntoVentaViewModel;
        this.insumosViewModel = insumosViewModel;
        this.productosViewModel = productosViewModel;
        this.corteCajaViewModel = corteCajaViewModel;
        paginaActual = inicioViewModel;
    }

    [RelayCommand]
    private void Navegar(string? seccion)
    {
        if (string.IsNullOrWhiteSpace(seccion))
        {
            return;
        }

        if (!EsAdministrador && seccion is "Inventario" or "Productos/Recetas" or "Usuarios")
        {
            return;
        }

        SeccionActiva = seccion;
        PaginaActual = seccion switch
        {
            "Inicio" => inicioViewModel,
            "Ventas" => puntoVentaViewModel,
            "Inventario" => insumosViewModel,
            "Productos/Recetas" => productosViewModel,
            "Usuarios" => usuariosViewModel,
            "Cortes" => corteCajaViewModel,
            _ => CrearPagina(seccion)
        };
    }

    partial void OnSeccionActivaChanged(string value)
    {
        OnPropertyChanged(nameof(TituloSeccion));
        OnPropertyChanged(nameof(EsInicioActivo));
        OnPropertyChanged(nameof(EsVentasActivo));
        OnPropertyChanged(nameof(EsInventarioActivo));
        OnPropertyChanged(nameof(EsProductosActivo));
        OnPropertyChanged(nameof(EsUsuariosActivo));
        OnPropertyChanged(nameof(EsCortesActivo));
    }

    [RelayCommand]
    private void CerrarSesion()
    {
        authService.CerrarSesion();
        CerrarSesionSolicitado?.Invoke();
    }

    private static PaginaViewModel CrearPagina(string seccion)
    {
        var descripcion = seccion switch
        {
            "Inicio" => "Resumen de la operación diaria de la panadería.",
            "Ventas" => "Registra y consulta las ventas del establecimiento.",
            "Inventario" => "Consulta existencias, movimientos e insumos por debajo del mínimo.",
            "Productos/Recetas" => "Administra productos y sus recetas de elaboración.",
            "Usuarios" => "Administra las cuentas y permisos del personal.",
            "Cortes" => "Consulta los cortes de caja y las diferencias registradas.",
            _ => "Sección de BakeryPOS."
        };

        return new PaginaViewModel(seccion, descripcion);
    }
}
