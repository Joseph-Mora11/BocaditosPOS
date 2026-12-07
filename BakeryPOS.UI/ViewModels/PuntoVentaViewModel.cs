using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BakeryPOS.UI.ViewModels;

public partial class PuntoVentaViewModel : ObservableObject
{
    private readonly IProductoService productoService;
    private readonly IVentaService ventaService;
    private readonly IInventarioService inventarioService;
    private readonly IAuthService authService;
    private readonly INotaVentaPdfService notaVentaPdfService;
    private readonly List<Producto> productos = [];
    private Func<decimal, Task<(decimal MontoRecibido, bool GenerarNotaPdf)?>>? mostrarDialogoCobro;
    private Func<string, Task<bool>>? confirmarAccion;
    private Func<Task>? mostrarDialogoVentas;

    public ObservableCollection<TicketVentaViewModel> VentasDelDia { get; } = [];
    public ObservableCollection<Producto> ProductosFiltrados { get; } = [];
    public ObservableCollection<ArticuloCarritoViewModel> Carrito { get; } = [];

    [ObservableProperty]
    private string textoBusqueda = string.Empty;

    [ObservableProperty]
    private Producto? productoSeleccionado;

    [ObservableProperty]
    private decimal total;

    [ObservableProperty]
    private string mensaje = string.Empty;

    [ObservableProperty]
    private string avisoStockBajo = string.Empty;

    [ObservableProperty]
    private bool mostrarAvisoStockBajo;

    public PuntoVentaViewModel(
        IProductoService productoService,
        IVentaService ventaService,
        IInventarioService inventarioService,
        IAuthService authService,
        INotaVentaPdfService notaVentaPdfService)
    {
        this.productoService = productoService;
        this.ventaService = ventaService;
        this.inventarioService = inventarioService;
        this.authService = authService;
        this.notaVentaPdfService = notaVentaPdfService;
        Carrito.CollectionChanged += (_, _) => ActualizarTotal();
    }

    partial void OnTextoBusquedaChanged(string value) => FiltrarProductos();

    public void ConfigurarDialogoCobro(Func<decimal, Task<(decimal MontoRecibido, bool GenerarNotaPdf)?>> mostrarDialogo)
    {
        mostrarDialogoCobro = mostrarDialogo;
    }

    public void ConfigurarConfirmacion(Func<string, Task<bool>> confirmar)
    {
        confirmarAccion = confirmar;
    }

    public void ConfigurarDialogoVentas(Func<Task> mostrarDialogo)
    {
        mostrarDialogoVentas = mostrarDialogo;
    }

    [RelayCommand]
    private async Task CargarProductosAsync()
    {
        var productosObtenidos = await productoService.ObtenerProductosActivosAsync();
        productos.Clear();
        productos.AddRange(productosObtenidos);
        FiltrarProductos();
        await CargarVentasDelDiaAsync();
    }

    [RelayCommand]
    private async Task CargarVentasDelDiaAsync()
    {
        var ventas = await ventaService.ObtenerVentasDelDiaAsync();
        VentasDelDia.Clear();
        foreach (var venta in ventas.Where(venta => venta.Estado == EstadoVenta.Completada))
        {
            VentasDelDia.Add(new TicketVentaViewModel(venta));
        }
    }

    [RelayCommand]
    private void AgregarProducto(Producto? producto)
    {
        if (producto is null)
        {
            producto = ProductoSeleccionado;
        }

        if (producto is null)
        {
            return;
        }

        var articulo = Carrito.FirstOrDefault(item => item.Producto.Id == producto.Id);
        if (articulo is null)
        {
            articulo = new ArticuloCarritoViewModel(producto);
            articulo.PropertyChanged += (_, _) => ActualizarTotal();
            Carrito.Add(articulo);
        }
        else
        {
            articulo.Cantidad++;
        }

        Mensaje = $"{producto.Nombre} agregado al carrito.";
        ActualizarTotal();
    }

    [RelayCommand]
    private void AumentarCantidad(ArticuloCarritoViewModel? articulo)
    {
        if (articulo is not null)
        {
            articulo.Cantidad++;
            ActualizarTotal();
        }
    }

    [RelayCommand]
    private void DisminuirCantidad(ArticuloCarritoViewModel? articulo)
    {
        if (articulo is null)
        {
            return;
        }

        if (articulo.Cantidad <= 1)
        {
            EliminarArticulo(articulo);
            return;
        }

        articulo.Cantidad--;
        ActualizarTotal();
    }

    [RelayCommand]
    private void EliminarArticulo(ArticuloCarritoViewModel? articulo)
    {
        if (articulo is not null)
        {
            Carrito.Remove(articulo);
            ActualizarTotal();
        }
    }

    [RelayCommand]
    private async Task CancelarPedidoAsync()
    {
        if (Carrito.Count == 0)
        {
            return;
        }

        if (confirmarAccion is null || !await confirmarAccion("¿Deseas vaciar el pedido actual?"))
        {
            return;
        }

        Carrito.Clear();
        ActualizarTotal();
        Mensaje = "Pedido cancelado.";
    }

    [RelayCommand]
    private async Task CancelarVentaAsync(TicketVentaViewModel? ticket)
    {
        var venta = ticket?.Venta;
        if (venta is null || venta.Estado != EstadoVenta.Completada)
        {
            return;
        }

        if (confirmarAccion is null || !await confirmarAccion($"¿Cancelar el ticket {venta.Folio} y devolver los insumos al inventario?"))
        {
            return;
        }

        await ventaService.CancelarVentaAsync(venta.Id);
        await CargarVentasDelDiaAsync();
        Mensaje = $"Ticket {venta.Folio} cancelado.";
    }

    [RelayCommand]
    private async Task GenerarNotaPdfAsync(TicketVentaViewModel? ticket)
    {
        if (ticket is null)
        {
            return;
        }

        await GenerarYMostrarNotaPdfAsync(ticket.Venta.Id);
        Mensaje = $"Nota PDF de la venta {ticket.Folio} abierta.";
    }

    private async Task GenerarYMostrarNotaPdfAsync(int ventaId)
    {
        var ruta = await notaVentaPdfService.GenerarPdfAsync(ventaId);
        Process.Start(new ProcessStartInfo
        {
            FileName = ruta,
            UseShellExecute = true
        });
    }

    [RelayCommand]
    private void AbrirCarpetaNotasPdf()
    {
        var rutaCarpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BakeryPOS", "NotasVentaPDF");
        Directory.CreateDirectory(rutaCarpeta);
        Process.Start(new ProcessStartInfo
        {
            FileName = rutaCarpeta,
            UseShellExecute = true
        });
    }

    [RelayCommand]
    private async Task AbrirVentasDelDiaAsync()
    {
        await CargarVentasDelDiaAsync();
        if (mostrarDialogoVentas is null)
        {
            throw new InvalidOperationException("No se configuró la ventana de últimas ventas.");
        }

        await mostrarDialogoVentas();
    }

    [RelayCommand]
    private async Task CobrarAsync()
    {
        if (Carrito.Count == 0)
        {
            Mensaje = "Agrega productos antes de cobrar.";
            return;
        }

        if (mostrarDialogoCobro is null)
        {
            throw new InvalidOperationException("No se configuró el diálogo de cobro.");
        }

        var datosCobro = await mostrarDialogoCobro(Total);
        if (!datosCobro.HasValue)
        {
            return;
        }

        var montoPagado = datosCobro.Value.MontoRecibido;
        if (montoPagado < Total)
        {
            Mensaje = "El pago recibido no cubre el total de la venta.";
            return;
        }

        var usuario = authService.UsuarioActual
            ?? throw new InvalidOperationException("No hay una sesión de usuario activa.");
        var totalVenta = Total;
        var venta = new Venta
        {
            Folio = $"V-{DateTime.Now:yyyyMMddHHmmssfff}-{Guid.NewGuid():N}",
            FechaHora = DateTime.Now,
            UsuarioId = usuario.Id,
            MontoRecibido = montoPagado,
            CambioEntregado = montoPagado - totalVenta,
            Estado = EstadoVenta.Completada,
            Detalles = Carrito.Select(articulo => new DetalleVenta
            {
                ProductoId = articulo.Producto.Id,
                Cantidad = articulo.Cantidad,
                PrecioUnitarioHistorico = articulo.Producto.PrecioVenta
            }).ToList()
        };

        await ventaService.RegistrarVentaAsync(venta);
        var cambio = venta.CambioEntregado!.Value;
        Carrito.Clear();
        ActualizarTotal();
        TextoBusqueda = string.Empty;
        Mensaje = $"Venta registrada. Cambio: {cambio:C2}.";

        if (datosCobro.Value.GenerarNotaPdf)
        {
            await GenerarYMostrarNotaPdfAsync(venta.Id);
        }

        var insumosBajoMinimo = await inventarioService.ObtenerInsumosBajoMinimoAsync();
        if (insumosBajoMinimo.Count > 0)
        {
            var nombres = string.Join(", ", insumosBajoMinimo.Select(insumo => insumo.Nombre));
            AvisoStockBajo = $"Stock bajo en {insumosBajoMinimo.Count} insumo(s): {nombres}.";
            MostrarAvisoStockBajo = true;
        }
        else
        {
            AvisoStockBajo = string.Empty;
            MostrarAvisoStockBajo = false;
        }
    }

    [RelayCommand]
    private void CerrarAvisoStockBajo()
    {
        MostrarAvisoStockBajo = false;
    }

    private void FiltrarProductos()
    {
        var filtro = TextoBusqueda.Trim();
        var coincidencias = productos
            .Where(producto => filtro.Length == 0 ||
                producto.Nombre.Contains(filtro, StringComparison.CurrentCultureIgnoreCase))
            .ToList();

        ProductosFiltrados.Clear();
        foreach (var producto in coincidencias)
        {
            ProductosFiltrados.Add(producto);
        }

        ProductoSeleccionado = ProductosFiltrados.FirstOrDefault();
    }

    private void ActualizarTotal()
    {
        Total = Carrito.Sum(articulo => articulo.Subtotal);
    }
}
