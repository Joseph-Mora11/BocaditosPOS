using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BakeryPOS.UI.ViewModels;

public partial class CorteCajaViewModel : ObservableObject
{
    private readonly ICorteService corteService;
    private readonly ICortePdfService cortePdfService;
    private readonly IAuthService authService;
    private Func<Task<(string NombreUsuario, string Contrasena)?>>? solicitarAutorizacionAdministrador;
    private Func<string, Task<bool>>? confirmarAccion;

    public ObservableCollection<CorteCaja> HistorialCortes { get; } = [];

    [ObservableProperty] private DateTime? fechaUltimoCorte;
    [ObservableProperty] private decimal efectivoContado;
    [ObservableProperty] private bool corteConfirmado;
    [ObservableProperty] private CorteCaja? resumenCorte;
    [ObservableProperty] private string mensaje = string.Empty;

    public bool EsAdministrador => authService.UsuarioActual?.Rol == RolUsuario.Administrador;

    public CorteCajaViewModel(ICorteService corteService, ICortePdfService cortePdfService, IAuthService authService)
    {
        this.corteService = corteService;
        this.cortePdfService = cortePdfService;
        this.authService = authService;
    }

    public void ConfigurarAutorizacionAdministrador(Func<Task<(string NombreUsuario, string Contrasena)?>> solicitarAutorizacion)
    {
        solicitarAutorizacionAdministrador = solicitarAutorizacion;
    }

    public void ConfigurarConfirmacion(Func<string, Task<bool>> confirmar)
    {
        confirmarAccion = confirmar;
    }

    [RelayCommand]
    private async Task CargarAsync()
    {
        var ultimoCorte = await corteService.ObtenerUltimoCorteAsync();
        FechaUltimoCorte = ultimoCorte?.FechaCierre;
        CorteConfirmado = false;
        ResumenCorte = null;
        await CargarHistorialAsync();
        OnPropertyChanged(nameof(EsAdministrador));
    }

    [RelayCommand]
    private async Task ConfirmarAsync()
    {
        if (EfectivoContado < 0)
        {
            Mensaje = "El efectivo contado no puede ser negativo.";
            return;
        }

        var usuario = authService.UsuarioActual
            ?? throw new InvalidOperationException("No hay una sesión de usuario activa.");
        int? administradorAutorizadorId = usuario.Rol == RolUsuario.Administrador ? usuario.Id : null;
        if (usuario.Rol != RolUsuario.Administrador)
        {
            if (solicitarAutorizacionAdministrador is null)
            {
                throw new InvalidOperationException("No se configuró la autorización de administrador.");
            }

            var credenciales = await solicitarAutorizacionAdministrador();
            if (!credenciales.HasValue)
            {
                return;
            }

            var administrador = await authService.ValidarAdministradorAsync(
                credenciales.Value.NombreUsuario,
                credenciales.Value.Contrasena);
            if (administrador is null)
            {
                Mensaje = "Las credenciales no corresponden a un administrador activo.";
                return;
            }

            administradorAutorizadorId = administrador.Id;
        }

        ResumenCorte = await corteService.CerrarCorteAsync(usuario.Id, EfectivoContado, administradorAutorizadorId);
        FechaUltimoCorte = ResumenCorte.FechaCierre;
        CorteConfirmado = true;
        await CargarHistorialAsync();
        var ruta = await cortePdfService.GenerarPdfAsync(ResumenCorte.Id);
        Mensaje = $"Corte registrado. PDF guardado en: {ruta}";
    }

    [RelayCommand]
    private async Task DescargarPdfAsync()
    {
        if (ResumenCorte is null)
        {
            Mensaje = "Confirma un corte para generar su PDF.";
            return;
        }

        var ruta = await cortePdfService.GenerarPdfAsync(ResumenCorte.Id);
        Mensaje = $"PDF guardado en: {ruta}";
    }

    [RelayCommand]
    private void AbrirCarpetaPdf()
    {
        var rutaCarpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BakeryPOS", "CortesPDF");
        Directory.CreateDirectory(rutaCarpeta);
        Process.Start(new ProcessStartInfo
        {
            FileName = rutaCarpeta,
            UseShellExecute = true
        });
    }

    [RelayCommand]
    private async Task RegenerarPdfAsync(CorteCaja? corte)
    {
        if (corte is null)
        {
            return;
        }

        var ruta = await cortePdfService.GenerarPdfAsync(corte.Id);
        Mensaje = $"PDF regenerado en: {ruta}";
    }

    [RelayCommand]
    private async Task EliminarCorteAsync(CorteCaja? corte)
    {
        if (corte is null)
        {
            return;
        }

        var usuario = authService.UsuarioActual;
        if (usuario?.Rol != RolUsuario.Administrador)
        {
            throw new UnauthorizedAccessException("Solo un administrador puede eliminar cortes.");
        }

        if (confirmarAccion is null)
        {
            throw new InvalidOperationException("No se configuró la confirmación de eliminación.");
        }

        var mensajeConfirmacion = $"¿Eliminar el corte del {corte.FechaCierre:dd/MM/yyyy HH:mm} por {corte.TotalVendidoSistema:C2}?";
        if (!await confirmarAccion(mensajeConfirmacion))
        {
            return;
        }

        await corteService.EliminarCorteAsync(corte.Id, usuario.Id);
        await CargarHistorialAsync();
        FechaUltimoCorte = HistorialCortes.FirstOrDefault()?.FechaCierre;
        if (ResumenCorte?.Id == corte.Id)
        {
            ResumenCorte = null;
            CorteConfirmado = false;
        }

        Mensaje = "Corte eliminado. Las ventas de su periodo se incluirán en el siguiente corte.";
    }

    private async Task CargarHistorialAsync()
    {
        var historial = await corteService.ObtenerHistorialAsync();
        HistorialCortes.Clear();
        foreach (var corte in historial)
        {
            HistorialCortes.Add(corte);
        }
    }
}
