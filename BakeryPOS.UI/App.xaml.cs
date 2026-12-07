using System.IO;
using System.Windows;
using BakeryPOS.Core.Interfaces;
using BakeryPOS.Data;
using BakeryPOS.Data.Servicios;
using BakeryPOS.UI.ViewModels;
using BakeryPOS.UI.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BakeryPOS.UI;

public partial class App : Application
{
    private ServiceProvider? proveedorServicios;
    private IServiceScope? alcanceAplicacion;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var carpetaDatos = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BakeryPOS");
        Directory.CreateDirectory(carpetaDatos);
        var rutaBaseDatos = Path.Combine(carpetaDatos, "bakery.db");

        var servicios = new ServiceCollection();
        servicios.AddDbContext<AppDbContext>(opciones =>
            opciones.UseSqlite($"Data Source={rutaBaseDatos}"));
        servicios.AddScoped<DatabaseInitializer>();
        servicios.AddScoped<IAuthService, AuthService>();
        servicios.AddScoped<IInventarioService, InventarioService>();
        servicios.AddScoped<IProductoService, ProductoService>();
        servicios.AddScoped<IVentaService, VentaService>();
        servicios.AddScoped<ICorteService, CorteService>();
        servicios.AddScoped<IUsuarioService, UsuarioService>();
        servicios.AddScoped<ICortePdfService, CortePdfService>();
        servicios.AddScoped<INotaVentaPdfService, NotaVentaPdfService>();
        servicios.AddTransient<LoginViewModel>();
        servicios.AddScoped<PuntoVentaViewModel>();
        servicios.AddScoped<InsumosViewModel>();
        servicios.AddScoped<ProductosViewModel>();
        servicios.AddScoped<CorteCajaViewModel>();
        servicios.AddScoped<UsuariosViewModel>();
        servicios.AddTransient<InicioViewModel>();
        servicios.AddTransient<MainViewModel>();
        servicios.AddTransient<LoginView>();
        servicios.AddTransient<MainWindow>();

        proveedorServicios = servicios.BuildServiceProvider();
        alcanceAplicacion = proveedorServicios.CreateScope();
        alcanceAplicacion.ServiceProvider.GetRequiredService<DatabaseInitializer>().Initialize();

        MostrarLogin(null);
    }

    private void MostrarLogin(MainWindow? ventanaAnterior)
    {
        var proveedor = alcanceAplicacion!.ServiceProvider;
        var login = proveedor.GetRequiredService<LoginView>();
        MainWindow? ventanaNueva = null;
        ventanaAnterior?.Hide();
        login.SesionIniciada += () =>
        {
            ventanaNueva = proveedor.GetRequiredService<MainWindow>();
            if (ventanaNueva.DataContext is MainViewModel viewModel)
            {
                viewModel.CerrarSesionSolicitado += () => MostrarLogin(ventanaNueva);
            }

            Application.Current.MainWindow = ventanaNueva;
            ventanaNueva.Show();
        };

        var inicioSesionCorrecto = login.ShowDialog() == true;
        if (inicioSesionCorrecto)
        {
            ventanaAnterior?.Close();
        }
        else if (ventanaAnterior is null)
        {
            Shutdown();
        }
        else
        {
            ventanaAnterior.Close();
            Shutdown();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        alcanceAplicacion?.Dispose();
        proveedorServicios?.Dispose();
        base.OnExit(e);
    }
}

