using System.Data;
using System.Security.Cryptography;
using System.Text;
using BakeryPOS.Core.Entidades;
using Microsoft.EntityFrameworkCore;

namespace BakeryPOS.Data;

public class DatabaseInitializer(AppDbContext contexto)
{
    public void Initialize()
    {
        contexto.Database.EnsureCreated();
        AsegurarColumnasVenta();
        AsegurarColumnaAutorizadoPor();

        if (!contexto.Usuarios.Any())
        {
            contexto.Usuarios.AddRange(
                new Usuario
                {
                    Nombre = "Administrador",
                    NombreUsuario = "admin",
                    PasswordHash = CrearHash("1234"),
                    Rol = RolUsuario.Administrador,
                    Activo = true
                },
                new Usuario
                {
                    Nombre = "Cajero",
                    NombreUsuario = "cajero",
                    PasswordHash = CrearHash("1234"),
                    Rol = RolUsuario.Cajero,
                    Activo = true
                });

            contexto.SaveChanges();
        }

        if (!contexto.Insumos.Any() && !contexto.Productos.Any())
        {
            var harina = new Insumo
            {
                Nombre = "Harina",
                UnidadMedida = UnidadMedida.Gramos,
                StockActual = 10000m,
                StockMinimo = 1000m,
                CostoUnitario = 0.02m
            };
            var huevo = new Insumo
            {
                Nombre = "Huevo",
                UnidadMedida = UnidadMedida.Piezas,
                StockActual = 120m,
                StockMinimo = 24m,
                CostoUnitario = 3.50m
            };
            var chocolate = new Insumo
            {
                Nombre = "Chocolate",
                UnidadMedida = UnidadMedida.Gramos,
                StockActual = 5000m,
                StockMinimo = 500m,
                CostoUnitario = 0.08m
            };

            var brownie = new Producto
            {
                Nombre = "Brownie",
                PrecioVenta = 35.00m,
                EsCompuesto = true,
                Activo = true,
                Receta =
                [
                    new RecetaItem { Insumo = harina, CantidadRequerida = 200m },
                    new RecetaItem { Insumo = huevo, CantidadRequerida = 2m },
                    new RecetaItem { Insumo = chocolate, CantidadRequerida = 150m }
                ]
            };
            var pastel = new Producto
            {
                Nombre = "Pastel de chocolate",
                PrecioVenta = 280.00m,
                EsCompuesto = true,
                Activo = true,
                Receta =
                [
                    new RecetaItem { Insumo = harina, CantidadRequerida = 500m },
                    new RecetaItem { Insumo = huevo, CantidadRequerida = 6m },
                    new RecetaItem { Insumo = chocolate, CantidadRequerida = 400m }
                ]
            };

            contexto.Productos.AddRange(brownie, pastel);
            contexto.SaveChanges();
        }
    }

    private void AsegurarColumnasVenta()
    {
        var conexion = contexto.Database.GetDbConnection();
        var cerrarConexion = conexion.State != ConnectionState.Open;
        if (cerrarConexion)
        {
            conexion.Open();
        }

        try
        {
            var columnas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var comando = conexion.CreateCommand())
            {
                comando.CommandText = "PRAGMA table_info('Ventas');";
                using var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    columnas.Add(lector.GetString(1));
                }
            }

            foreach (var columna in new[] { "MontoRecibido", "CambioEntregado" })
            {
                if (columnas.Contains(columna))
                {
                    continue;
                }

                using var comando = conexion.CreateCommand();
                comando.CommandText = $"ALTER TABLE \"Ventas\" ADD COLUMN \"{columna}\" TEXT NULL;";
                comando.ExecuteNonQuery();
            }
        }
        finally
        {
            if (cerrarConexion)
            {
                conexion.Close();
            }
        }
    }

    private void AsegurarColumnaAutorizadoPor()
    {
        var conexion = contexto.Database.GetDbConnection();
        var cerrarConexion = conexion.State != ConnectionState.Open;
        if (cerrarConexion)
        {
            conexion.Open();
        }

        try
        {
            using var comandoColumnas = conexion.CreateCommand();
            comandoColumnas.CommandText = "PRAGMA table_info('CortesCaja');";
            using var lector = comandoColumnas.ExecuteReader();
            var existeColumna = false;
            while (lector.Read())
            {
                if (string.Equals(lector.GetString(1), "AutorizadoPor", StringComparison.OrdinalIgnoreCase))
                {
                    existeColumna = true;
                    break;
                }
            }

            lector.Close();
            if (!existeColumna)
            {
                using var comandoAlterar = conexion.CreateCommand();
                comandoAlterar.CommandText = "ALTER TABLE \"CortesCaja\" ADD COLUMN \"AutorizadoPor\" TEXT NULL;";
                comandoAlterar.ExecuteNonQuery();
            }
        }
        finally
        {
            if (cerrarConexion)
            {
                conexion.Close();
            }
        }
    }

    private static string CrearHash(string contrasena)
    {
        const int iteraciones = 600_000;
        var sal = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(contrasena),
            sal,
            iteraciones,
            HashAlgorithmName.SHA256,
            32);

        return $"pbkdf2-sha256:{iteraciones}:{Convert.ToBase64String(sal)}:{Convert.ToBase64String(hash)}";
    }
}
