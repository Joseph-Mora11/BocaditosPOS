using System.Collections.ObjectModel;
using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BakeryPOS.UI.ViewModels;

public partial class ProductosViewModel : ObservableObject
{
    private readonly IProductoService productoService;
    private readonly IInventarioService inventarioService;
    private readonly List<Insumo> insumosDisponibles = [];
    private readonly List<Producto> todosLosProductos = [];
    public ObservableCollection<Producto> Productos { get; } = [];
    public ObservableCollection<ItemRecetaViewModel> Receta { get; } = [];

    [ObservableProperty] private Producto? productoSeleccionado;
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private decimal precioVenta;
    [ObservableProperty] private bool esCompuesto;
    [ObservableProperty] private bool activo = true;
    [ObservableProperty] private Insumo? insumoRecetaSeleccionado;
    [ObservableProperty] private decimal cantidadRequerida;
    [ObservableProperty] private string mensaje = string.Empty;
    [ObservableProperty] private bool mostrarSoloActivos = true;

    public IReadOnlyList<Insumo> InsumosDisponibles => insumosDisponibles;
    public decimal CostoEstimado => Receta.Sum(item => item.CantidadRequerida * item.Insumo.CostoUnitario);
    public decimal MargenEstimado => PrecioVenta - CostoEstimado;

    public ProductosViewModel(IProductoService productoService, IInventarioService inventarioService)
    {
        this.productoService = productoService;
        this.inventarioService = inventarioService;
        Receta.CollectionChanged += (_, e) =>
        {
            if (e.NewItems is not null)
            {
                foreach (ItemRecetaViewModel item in e.NewItems)
                {
                    item.PropertyChanged += (_, _) => NotificarCostos();
                }
            }
            NotificarCostos();
        };
    }

    partial void OnPrecioVentaChanged(decimal value) => OnPropertyChanged(nameof(MargenEstimado));
    partial void OnMostrarSoloActivosChanged(bool value) => AplicarFiltroProductos();

    private void NotificarCostos()
    {
        OnPropertyChanged(nameof(CostoEstimado));
        OnPropertyChanged(nameof(MargenEstimado));
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        var productos = await productoService.ObtenerProductosAsync();
        todosLosProductos.Clear();
        todosLosProductos.AddRange(productos);
        AplicarFiltroProductos();

        insumosDisponibles.Clear();
        insumosDisponibles.AddRange(await inventarioService.ObtenerInsumosAsync());
        OnPropertyChanged(nameof(InsumosDisponibles));
    }

    partial void OnProductoSeleccionadoChanged(Producto? value)
    {
        Nombre = value?.Nombre ?? string.Empty;
        PrecioVenta = value?.PrecioVenta ?? 0m;
        EsCompuesto = value?.EsCompuesto ?? false;
        Activo = value?.Activo ?? true;
        Receta.Clear();
        if (value is not null)
        {
            foreach (var item in value.Receta)
            {
                var insumo = insumosDisponibles.FirstOrDefault(disponible => disponible.Id == item.InsumoId);
                if (insumo is not null)
                {
                    Receta.Add(new ItemRecetaViewModel(insumo, item.CantidadRequerida));
                }
            }
        }

        Mensaje = string.Empty;
    }

    [RelayCommand]
    private void Nuevo()
    {
        ProductoSeleccionado = null;
        Nombre = string.Empty;
        PrecioVenta = 0m;
        EsCompuesto = false;
        Activo = true;
        Receta.Clear();
        Mensaje = string.Empty;
    }

    [RelayCommand]
    private void AgregarInsumoReceta()
    {
        if (!EsCompuesto)
        {
            Mensaje = "Activa la opción de producto compuesto para editar su receta.";
            return;
        }

        if (InsumoRecetaSeleccionado is null || CantidadRequerida <= 0)
        {
            Mensaje = "Selecciona un insumo y una cantidad mayor que cero.";
            return;
        }

        if (Receta.Any(item => item.Insumo.Id == InsumoRecetaSeleccionado.Id))
        {
            Mensaje = "Ese insumo ya está en la receta.";
            return;
        }

        Receta.Add(new ItemRecetaViewModel(InsumoRecetaSeleccionado, CantidadRequerida));
        InsumoRecetaSeleccionado = null;
        CantidadRequerida = 0m;
        Mensaje = string.Empty;
    }

    [RelayCommand]
    private void QuitarInsumoReceta(ItemRecetaViewModel? item)
    {
        if (item is not null)
        {
            Receta.Remove(item);
        }
    }

    [RelayCommand]
    private async Task EliminarAsync()
    {
        if (ProductoSeleccionado is null)
        {
            Mensaje = "Selecciona un producto para eliminar.";
            return;
        }

        try
        {
            await productoService.EliminarProductoAsync(ProductoSeleccionado.Id);
            ProductoSeleccionado = null;
            await CargarAsync();
            Mensaje = "Producto eliminado.";
        }
        catch (InvalidOperationException ex)
        {
            Mensaje = ex.Message;
        }
    }

    private void AplicarFiltroProductos()
    {
        var idSeleccionado = ProductoSeleccionado?.Id;
        Productos.Clear();
        foreach (var producto in todosLosProductos.Where(item => !MostrarSoloActivos || item.Activo))
        {
            Productos.Add(producto);
        }

        if (idSeleccionado.HasValue)
        {
            ProductoSeleccionado = Productos.FirstOrDefault(item => item.Id == idSeleccionado.Value);
        }
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        try
        {
            var producto = new Producto
            {
                Id = ProductoSeleccionado?.Id ?? 0,
                Nombre = Nombre.Trim(),
                PrecioVenta = PrecioVenta,
                EsCompuesto = EsCompuesto,
                Activo = Activo,
                Receta = Receta.Select(item => new RecetaItem
                {
                    InsumoId = item.Insumo.Id,
                    CantidadRequerida = item.CantidadRequerida
                }).ToList()
            };

            await productoService.GuardarProductoAsync(producto);
            await CargarAsync();
            ProductoSeleccionado = Productos.FirstOrDefault(item => item.Id == producto.Id) ?? Productos.LastOrDefault();
            Mensaje = "Producto guardado.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Mensaje = ex.Message;
        }
    }
}
