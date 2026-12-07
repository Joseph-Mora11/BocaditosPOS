# Instrucciones de Copilot para BakeryPOS

Estas reglas son obligatorias para todo cambio de código en este repositorio. Antes de proponer o implementar cambios, consulta también `ARCHITECTURE.md` y respeta sus límites de arquitectura.

## Stack y proyectos

- Usa C# con .NET 8 o superior, WPF para la interfaz, SQLite con Entity Framework Core para persistencia y CommunityToolkit.Mvvm para MVVM.
- Mantén la solución dividida en estos tres proyectos: `BakeryPOS.Core`, `BakeryPOS.Data` y `BakeryPOS.UI`.
- `BakeryPOS.Core` contiene entidades, enums e interfaces de servicios y repositorios. No debe depender de WPF, Entity Framework Core, SQLite ni de los proyectos de infraestructura o UI.
- `BakeryPOS.Data` contiene el `DbContext` de SQLite, las migraciones y las implementaciones de repositorios y servicios. Puede depender de `BakeryPOS.Core`.
- `BakeryPOS.UI` contiene la aplicación WPF, vistas y ViewModels. Usa las interfaces de `BakeryPOS.Core`; no accedas desde la UI directamente al `DbContext` ni mezcles persistencia con presentación.
- No crees proyectos ni capas adicionales salvo que se solicite expresamente.

## Reglas obligatorias de código

- Representa todo dinero con `decimal` y todas las cantidades de insumos con `decimal`. Nunca uses `float` o `double` para esos valores.
- Usa CommunityToolkit.Mvvm para implementar MVVM; conserva la separación entre vistas, ViewModels y servicios.
- Mantén el código simple, claro y enfocado. Evita sobre-ingeniería, abstracciones especulativas y patrones innecesarios.
- Usa nombres en español para clases, propiedades, métodos, variables e identificadores del dominio y la aplicación.
- Escribe en español todo texto visible para el usuario, incluidos mensajes de UI, validaciones y errores.
- No agregues dependencias, tecnologías o convenciones arquitectónicas alternativas sin autorización explícita.

## Al realizar cambios

- Ubica cada tipo nuevo o modificado en el proyecto que corresponda a su responsabilidad.
- Conserva las dependencias dirigidas hacia `BakeryPOS.Core`; no agregues referencias desde Core hacia UI o Data.
- Evita trasladar lógica de negocio a las vistas o detalles de persistencia a los ViewModels.
- Actualiza o añade pruebas cuando el cambio lo requiera y ejecuta las validaciones pertinentes disponibles en la solución.
