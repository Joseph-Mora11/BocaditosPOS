# Bocaditos POS

Aplicación de punto de venta de escritorio para una panadería o pastelería. Bocaditos reúne ventas, recetas, inventario de insumos y cortes de caja en una interfaz WPF en español, diseñada para operar localmente sin depender de una conexión a Internet.

## Problema que resuelve

En una operación pequeña, vender productos elaborados sin vincularlos a sus recetas dificulta conocer el consumo real de materia prima, detectar faltantes y cuadrar el efectivo al cierre. Bocaditos relaciona productos compuestos con sus ingredientes: al registrar una venta descuenta automáticamente las cantidades requeridas; al cancelar una venta, devuelve el inventario correspondiente. También permite realizar un corte ciego —el cajero registra el efectivo contado antes de ver el esperado— y exige autorización de un administrador cuando el cajero confirma el corte.

## Características principales

- Punto de venta optimizado para teclado y ratón, con búsqueda, carrito, cobro y cálculo de cambio.
- Catálogo de productos y recetas compuestas vinculadas con insumos.
- Control de existencias, compras, mermas y avisos de stock bajo.
- Cancelación de tickets con devolución de insumos y registro de movimientos.
- Corte ciego, autorización de administrador para cortes de cajero e historial de cierres.
- Generación de cortes y notas de venta en PDF.
- Persistencia local con SQLite para el funcionamiento offline.

## Stack tecnológico

- C# y .NET (los proyectos están configurados actualmente para `net11.0` y `net11.0-windows`).
- WPF para la interfaz de escritorio.
- CommunityToolkit.Mvvm para ViewModels y comandos MVVM.
- Entity Framework Core con el proveedor SQLite.
- QuestPDF para los documentos PDF.

> **Modo SQLite:** la aplicación usa una base SQLite local, pero la configuración actual no establece explícitamente `journal_mode=WAL`. Por eso este README no afirma que WAL esté habilitado. Si se configura en una versión posterior, puede actualizarse esta nota.

## Arquitectura

La solución mantiene tres proyectos y dependencias dirigidas hacia Core:

```mermaid
flowchart LR
	Core["BakeryPOS.Core<br/>Entidades, enums e interfaces"]
	Data["BakeryPOS.Data<br/>EF Core, SQLite y servicios"]
	UI["BakeryPOS.UI<br/>WPF, vistas y ViewModels"]

	Data --> Core
	UI --> Core
	UI --> Data
```

- **BakeryPOS.Core:** entidades del dominio, enumeraciones e interfaces de servicios. No depende de WPF ni de EF Core.
- **BakeryPOS.Data:** `AppDbContext`, configuración relacional de EF Core/SQLite e implementaciones de autenticación, inventario, ventas, cortes y generación de PDF. Los cambios de venta e inventario que requieren consistencia se ejecutan dentro de transacciones.
- **BakeryPOS.UI:** aplicación WPF, vistas XAML, ViewModels y configuración de dependencias. La interfaz consume servicios y ViewModels; no consulta directamente el contexto de datos.
- **Inyección de dependencias:** `BakeryPOS.UI/App.xaml.cs` registra el contexto SQLite, los servicios y los ViewModels mediante `Microsoft.Extensions.DependencyInjection`.

El esquema se crea al iniciar mediante `EnsureCreated`; no se usa un flujo de migraciones de EF Core en la configuración actual.

## Modelo y reglas de negocio

| Entidad | Responsabilidad |
|---|---|
| `Usuario` | Datos de acceso, rol, estado activo y relación con ventas y cortes. |
| `Producto` | Producto ofrecido, precio, estado y si se compone de una receta. |
| `Insumo` | Materia prima, unidad de medida, existencias, mínimo y costo unitario. |
| `RecetaItem` | Relaciona un producto con un insumo y su cantidad requerida por unidad vendida. |
| `Venta` | Folio, fecha y hora local, cajero, total, estado y datos de pago disponibles. |
| `DetalleVenta` | Producto, cantidad, precio histórico y subtotal de una venta. |
| `MovimientoInventario` | Registro de entradas, salidas por venta, mermas y ajustes. |
| `CorteCaja` | Periodo, cajero, importes de sistema y físicos, diferencia y administrador autorizador opcional. |

Reglas implementadas:

- El precio de cada producto se congela en el detalle al registrar la venta.
- Para productos compuestos, una transacción descuenta `cantidad vendida × cantidad requerida` de cada insumo y registra los movimientos de salida. Se permite que el stock quede negativo.
- Cancelar una venta completada actualiza su estado, devuelve los insumos usados por sus recetas y deja movimientos de ajuste.
- Las cantidades de insumos y los importes monetarios se representan con `decimal`.
- El corte ciego calcula el total de ventas completadas desde el cierre anterior y conserva efectivo contado y diferencia. Un usuario con rol cajero debe presentar credenciales de un administrador activo para autorizarlo; el sistema guarda el nombre del autorizador.
- Las fechas de ventas, inventario y cortes se generan con hora local del equipo y los filtros diarios usan la fecha local.

## Requisitos

- Windows, necesario para ejecutar la interfaz WPF.
- .NET SDK compatible con los frameworks configurados en los proyectos. En esta versión el destino es .NET 11 (`net11.0` / `net11.0-windows`).
- Visual Studio con carga de trabajo de desarrollo de escritorio de .NET, o la CLI de .NET.

## Instalación y ejecución local

Desde la carpeta raíz del repositorio:

```powershell
dotnet restore .\BakeryPOS.slnx
dotnet build .\BakeryPOS.slnx
dotnet run --project .\BakeryPOS.UI\BakeryPOS.UI.csproj
```

En el primer inicio se crea la base local y se insertan datos de demostración si la base está vacía. Credenciales iniciales:

| Rol | Usuario | Contraseña |
|---|---|---|
| Administrador | `admin` | `1234` |
| Cajero | `cajero` | `1234` |

> Son credenciales de demostración para una instalación local. Cámbialas antes de usar la aplicación con datos reales.

### Datos y documentos

La base de datos se guarda en:

```text
%LOCALAPPDATA%\BakeryPOS\bakery.db
```

Los PDF se guardan bajo la misma carpeta de datos de usuario:

```text
%LOCALAPPDATA%\BakeryPOS\CortesPDF\
%LOCALAPPDATA%\BakeryPOS\NotasVentaPDF\
```

El acceso a la base y a los documentos es local. No se requiere Internet para el uso normal después de instalar/restaurar las dependencias.

## Capturas de pantalla

Añade las imágenes en `docs/images/` para completar estos espacios:

- **Inicio de sesión:** `docs/images/login.png`

  ![Pantalla de inicio de sesión](docs/images/login.png)

- **Punto de venta:** `docs/images/pos.png`

  ![Pantalla de punto de venta](docs/images/pos.png)

- **Inventario:** `docs/images/inventario.png`

  ![Gestión de inventario](docs/images/inventario.png)

- **Corte de caja:** `docs/images/corte.png`

  ![Pantalla de corte de caja](docs/images/corte.png)

## Estructura del repositorio

```text
BakeryPOS.slnx
BakeryPOS.Core/   # Dominio e interfaces
BakeryPOS.Data/   # Persistencia y servicios
BakeryPOS.UI/     # Aplicación WPF y presentación
```
