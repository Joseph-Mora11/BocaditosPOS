using System.Collections.ObjectModel;
using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BakeryPOS.UI.ViewModels;

public partial class InicioViewModel(IVentaService ventaService, IInventarioService inventarioService) : ObservableObject
{
    public ObservableCollection<Insumo> InsumosBajoStock { get; } = [];

    [ObservableProperty] private decimal totalVendidoHoy;
    [ObservableProperty] private int ventasHoy;

    [RelayCommand]
    private async Task CargarAsync()
    {
        var ventas = await ventaService.ObtenerVentasDelDiaAsync();
        var completadas = ventas.Where(venta => venta.Estado == EstadoVenta.Completada).ToList();
        TotalVendidoHoy = completadas.Sum(venta => venta.Total);
        VentasHoy = completadas.Count;

        InsumosBajoStock.Clear();
        foreach (var insumo in await inventarioService.ObtenerInsumosBajoMinimoAsync())
        {
            InsumosBajoStock.Add(insumo);
        }
    }
}
