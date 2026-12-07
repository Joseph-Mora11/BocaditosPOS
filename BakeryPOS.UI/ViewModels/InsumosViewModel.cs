using System.Collections.ObjectModel;
using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BakeryPOS.UI.ViewModels;

public partial class InsumosViewModel(IInventarioService inventarioService) : ObservableObject
{
    public ObservableCollection<Insumo> Insumos { get; } = [];

    [ObservableProperty] private Insumo? insumoSeleccionado;
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private UnidadMedida unidadMedida;
    [ObservableProperty] private decimal stockActual;
    [ObservableProperty] private decimal stockMinimo;
    [ObservableProperty] private decimal costoUnitario;
    [ObservableProperty] private decimal cantidadMovimiento;
    [ObservableProperty] private string motivoMovimiento = string.Empty;
    [ObservableProperty] private string mensaje = string.Empty;

    public Array UnidadesMedida => Enum.GetValues<UnidadMedida>();

    [RelayCommand]
    private async Task CargarAsync()
    {
        var insumos = await inventarioService.ObtenerInsumosAsync();
        Insumos.Clear();
        foreach (var insumo in insumos)
        {
            Insumos.Add(insumo);
        }
    }

    partial void OnInsumoSeleccionadoChanged(Insumo? value)
    {
        Nombre = value?.Nombre ?? string.Empty;
        UnidadMedida = value?.UnidadMedida ?? BakeryPOS.Core.Entidades.UnidadMedida.Gramos;
        StockActual = value?.StockActual ?? 0m;
        StockMinimo = value?.StockMinimo ?? 0m;
        CostoUnitario = value?.CostoUnitario ?? 0m;
        Mensaje = string.Empty;
    }

    [RelayCommand]
    private async Task NuevoAsync()
    {
        InsumoSeleccionado = null;
        Nombre = string.Empty;
        UnidadMedida = BakeryPOS.Core.Entidades.UnidadMedida.Gramos;
        StockActual = 0m;
        StockMinimo = 0m;
        CostoUnitario = 0m;
        Mensaje = string.Empty;
        await Task.CompletedTask;
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        try
        {
            var insumo = new Insumo
            {
                Id = InsumoSeleccionado?.Id ?? 0,
                Nombre = Nombre.Trim(),
                UnidadMedida = UnidadMedida,
                StockActual = StockActual,
                StockMinimo = StockMinimo,
                CostoUnitario = CostoUnitario
            };
            await inventarioService.GuardarInsumoAsync(insumo);
            await CargarAsync();
            InsumoSeleccionado = Insumos.FirstOrDefault(item => item.Id == insumo.Id) ?? Insumos.LastOrDefault();
            Mensaje = "Insumo guardado.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Mensaje = ex.Message;
        }
    }

    [RelayCommand]
    private async Task RegistrarEntradaAsync()
    {
        await RegistrarMovimientoAsync(entrada: true);
    }

    [RelayCommand]
    private async Task RegistrarMermaAsync()
    {
        await RegistrarMovimientoAsync(entrada: false);
    }

    private async Task RegistrarMovimientoAsync(bool entrada)
    {
        if (InsumoSeleccionado is null)
        {
            Mensaje = "Selecciona un insumo existente para registrar el movimiento.";
            return;
        }

        try
        {
            var idSeleccionado = InsumoSeleccionado.Id;
            if (entrada)
            {
                await inventarioService.RegistrarEntradaCompraAsync(idSeleccionado, CantidadMovimiento, MotivoMovimiento);
            }
            else
            {
                await inventarioService.RegistrarMermaAsync(idSeleccionado, CantidadMovimiento, MotivoMovimiento);
            }

            await CargarAsync();
            InsumoSeleccionado = Insumos.FirstOrDefault(item => item.Id == idSeleccionado);
            CantidadMovimiento = 0m;
            MotivoMovimiento = string.Empty;
            Mensaje = entrada ? "Entrada registrada." : "Merma registrada.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Mensaje = ex.Message;
        }
    }
}
