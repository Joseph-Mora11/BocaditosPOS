# Arquitectura de BakeryPOS

## Stack obligatorio

- **Lenguaje y plataforma:** C# con .NET 8 o superior.
- **Interfaz:** WPF.
- **Persistencia:** SQLite mediante Entity Framework Core.
- **MVVM:** CommunityToolkit.Mvvm.

No se deben incorporar tecnologías alternativas para estas responsabilidades sin una decisión explícita del proyecto.

## Estructura de la solución

La solución se divide en exactamente estos tres proyectos, cada uno con una responsabilidad definida:

### `BakeryPOS.Core`

Contiene el modelo central del negocio:

- Entidades y enums.
- Interfaces de servicios y repositorios.

No debe depender de WPF, Entity Framework Core, SQLite ni de `BakeryPOS.Data` o `BakeryPOS.UI`.

### `BakeryPOS.Data`

Contiene el acceso a datos y las implementaciones de infraestructura:

- `DbContext` de Entity Framework Core configurado para SQLite.
- Migraciones de Entity Framework Core.
- Implementaciones de repositorios y servicios declarados en `BakeryPOS.Core`.

Puede depender de `BakeryPOS.Core`. No debe contener la interfaz WPF ni lógica de presentación.

### `BakeryPOS.UI`

Contiene la aplicación de escritorio WPF y su presentación:

- Vistas XAML y código asociado a la interfaz.
- ViewModels implementados con CommunityToolkit.Mvvm.
- Composición de la aplicación y configuración de dependencias necesaria para conectar la presentación con los servicios.

La UI debe comunicarse con el modelo de negocio mediante las interfaces de `BakeryPOS.Core`; no debe acceder directamente al `DbContext` ni implementar persistencia.

## Reglas de dependencias

- Las dependencias deben apuntar hacia el núcleo: `BakeryPOS.Data` y `BakeryPOS.UI` pueden depender de `BakeryPOS.Core`.
- `BakeryPOS.Core` no depende de los otros proyectos ni de detalles de infraestructura o presentación.
- La configuración de SQLite, Entity Framework Core y sus migraciones pertenece únicamente a `BakeryPOS.Data`.
- Las vistas no deben contener lógica de negocio o acceso a datos. La lógica de presentación corresponde a los ViewModels; las operaciones de negocio, a los servicios.
- Evita añadir proyectos, capas, patrones o abstracciones que no sean necesarios para cumplir una responsabilidad concreta.

## Reglas de código

- Usa `decimal` para todos los importes monetarios.
- Usa `decimal` para las cantidades de insumos; no uses tipos de punto flotante para dinero ni para esas cantidades.
- Mantén las implementaciones simples y legibles. No introduzcas sobre-ingeniería, patrones innecesarios ni duplicación evitable.
- Usa nombres en español para clases, propiedades, métodos, variables y demás identificadores del dominio y la aplicación.
- Escribe en español todos los textos y mensajes visibles para el usuario, incluidos etiquetas, validaciones y errores de UI.
- Sigue las convenciones idiomáticas de C# y WPF sin sacrificar la coherencia del idioma del proyecto.
