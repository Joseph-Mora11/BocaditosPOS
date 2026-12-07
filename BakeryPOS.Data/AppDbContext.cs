using BakeryPOS.Core.Entidades;
using Microsoft.EntityFrameworkCore;

namespace BakeryPOS.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Insumo> Insumos => Set<Insumo>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<RecetaItem> RecetaItems => Set<RecetaItem>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<CorteCaja> CortesCaja => Set<CorteCaja>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entidad =>
        {
            entidad.HasIndex(usuario => usuario.NombreUsuario).IsUnique();
            entidad.HasMany(usuario => usuario.Ventas)
                .WithOne(venta => venta.Usuario)
                .HasForeignKey(venta => venta.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
            entidad.HasMany(usuario => usuario.CortesCaja)
                .WithOne(corte => corte.Usuario)
                .HasForeignKey(corte => corte.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Insumo>(entidad =>
        {
            entidad.Property(insumo => insumo.StockActual).HasPrecision(18, 4);
            entidad.Property(insumo => insumo.StockMinimo).HasPrecision(18, 4);
            entidad.Property(insumo => insumo.CostoUnitario).HasPrecision(18, 2);
            entidad.HasMany(insumo => insumo.Recetas)
                .WithOne(item => item.Insumo)
                .HasForeignKey(item => item.InsumoId)
                .OnDelete(DeleteBehavior.Restrict);
            entidad.HasMany(insumo => insumo.MovimientosInventario)
                .WithOne(movimiento => movimiento.Insumo)
                .HasForeignKey(movimiento => movimiento.InsumoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Producto>(entidad =>
        {
            entidad.Property(producto => producto.PrecioVenta).HasPrecision(18, 2);
            entidad.HasMany(producto => producto.Receta)
                .WithOne(item => item.Producto)
                .HasForeignKey(item => item.ProductoId)
                .OnDelete(DeleteBehavior.Cascade);
            entidad.HasMany(producto => producto.DetallesVenta)
                .WithOne(detalle => detalle.Producto)
                .HasForeignKey(detalle => detalle.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RecetaItem>(entidad =>
        {
            entidad.Property(item => item.CantidadRequerida).HasPrecision(18, 4);
            entidad.HasIndex(item => new { item.ProductoId, item.InsumoId }).IsUnique();
        });

        modelBuilder.Entity<Venta>(entidad =>
        {
            entidad.Property(venta => venta.Folio).IsRequired();
            entidad.HasIndex(venta => venta.Folio).IsUnique();
            entidad.Property(venta => venta.Total).HasPrecision(18, 2);
            entidad.Property(venta => venta.MontoRecibido).HasPrecision(18, 2);
            entidad.Property(venta => venta.CambioEntregado).HasPrecision(18, 2);
            entidad.HasMany(venta => venta.Detalles)
                .WithOne(detalle => detalle.Venta)
                .HasForeignKey(detalle => detalle.VentaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DetalleVenta>(entidad =>
        {
            entidad.Property(detalle => detalle.PrecioUnitarioHistorico).HasPrecision(18, 2);
            entidad.Property(detalle => detalle.Subtotal).HasPrecision(18, 2);
        });

        modelBuilder.Entity<MovimientoInventario>()
            .Property(movimiento => movimiento.Cantidad)
            .HasPrecision(18, 4);

        modelBuilder.Entity<CorteCaja>(entidad =>
        {
            entidad.Property(corte => corte.AutorizadoPor).HasMaxLength(100);
            entidad.Property(corte => corte.TotalVendidoSistema).HasPrecision(18, 2);
            entidad.Property(corte => corte.TotalContadoFisico).HasPrecision(18, 2);
            entidad.Property(corte => corte.Diferencia).HasPrecision(18, 2);
        });
    }
}
