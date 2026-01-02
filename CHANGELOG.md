# Changelog - FlexiAI

Todos los cambios notables en este proyecto serán documentados en este archivo.

El formato se basa en [Keep a Changelog](https://keepachangelog.com/en/1.0.0/) y este proyecto se adhiere a [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.7.0-fase07] - 2026-01-02

### Añadido
- **Base de Interfaz de Usuario (WPF)**: Lanzamiento oficial de la capa visual del proyecto.
    - Integración de **Material Design In XAML** con un tema oscuro moderno y paleta `DeepPurple`.
    - Adopción del patrón **MVVM** mediante el uso de `CommunityToolkit.Mvvm`.
    - Configuración de **Inyección de Dependencias** en `App.xaml.cs` utilizando `Microsoft.Extensions.Hosting` para desacoplar servicios y vistas.
    - Estructura de navegación base y barra de estado vinculada al `MainViewModel`.

## [0.6.0-fase06] - 2026-01-02

### Añadido
- **Arquitectura de Scripting (Roslyn)**: Integración de un potente motor de ejecución de código C# dinámico.
    - Implementación de `RoslynScriptEngine` con **caché de compilación** concurrente para minimizar la sobrecarga en tiempo de ejecución.
    - Definición de `ScriptGlobals` proporcionando acceso seguro a `Document`, `Batch`, `Metadata` y `Logger` dentro de los scripts.
    - Integración en `PipelineEngine` para ejecutar lógica de "Pre-ejecución" en cada paso.
- **Control de Flujo Dinámico**: Los scripts ahora pueden decidir si un paso debe ser omitido mediante la propiedad `SkipStep`.
- **Tests de Scripting**: Suite `ScriptingTests.cs` validando la manipulación de datos y la orquestación condicional.

## [0.5.0-fase05] - 2026-01-02

### Añadido
- **Motor de Pipeline (PipelineEngine)**: Implementación de la lógica de orquestación secuencial de módulos de procesamiento.
    - Sistema de eventos completo (`OnPipelineStart`, `OnStepEnd`, etc.) para seguimiento de ejecución.
    - Manejo robusto de errores que detiene el flujo en caso de fallo crítico.
    - Integración con el `ModuleRegistry` para la instanciación dinámica de plugins.
- **Procesador de Lotes (BatchProcessor)**: Capacidad de procesar múltiples documentos secuencialmente o en paralelo (`Task.WhenAll`).
- **Contexto de Ejecución**: `PipelineContext` y `PipelineResult` para gestionar el estado y reportar resultados detallados.
- **Logging Interno**: Implementación de `InternalLogger` para depuración durante la ejecución del pipeline.

## [0.4.0-fase04] - 2026-01-02

### Añadido
- **Arquitectura de Plugins**: Implementación de un sistema modular para el procesamiento de documentos.
    - Interfaz `IProcessModule` y clase base `ProcessModuleBase` en `Abstractions`.
    - Atributo `ExportModuleAttribute` para el descubrimiento automático de componentes.
    - `IModuleContext` para proporcionar datos y servicios (Logger) a los módulos durante la ejecución.
- **Sistema de Descubrimiento (PluginLoader)**: Mecanismo basado en reflexión capaz de cargar módulos tanto integrados en el core como desde assemblies (.dll) externos.
- **Registro Centralizado (ModuleRegistry)**: Gestor encargado de inventariar los módulos disponibles, sus tipos y categorías.
- **Infraestructura de Pruebas**: Añadido soporte para `Moq` y creación de `MockModule` para validar el ciclo de vida de los plugins.

## [0.3.0-fase03] - 2026-01-02

### Añadido
- **Sistema de Repositorios**: Implementación del patrón Repository para el acceso a datos.
    - Interfaces `IConfigurationRepository`, `IBatchRepository` y `IDocumentRepository` en `Abstractions`.
    - Implementaciones `FileSystem` para almacenamiento local/red de configuraciones, lotes y binarios de documentos.
    - Implementaciones `Http` mediante `HttpClient` para integración con APIs remotas.
- **RepositoryFactory**: Sistema de factoría para conmutar dinámicamente entre almacenamiento local y remoto.
- **Inyección de Dependencias**: Configuración de `IServiceCollection` para la capa de infraestructura.
- **Tests de Integración**: Suite `FileSystemRepositoryTests.cs` validando el ciclo de vida completo de persistencia en disco.

## [0.2.0-fase02] - 2026-01-02

### Añadido
- **Modelo de Datos Core**: Definición de las entidades fundamentales en `FlexiAI.Abstractions`.
    - `Batch`: Entidad para la gestión de lotes de trabajo.
    - `Document`: Representación de documentos individuales con seguimiento de estado.
    - `Metadata`: Clase envolvente para metadatos dinámicos con soporte para tipado fuerte.
    - `Configuration`: Modelo para la configuración de flujos de procesamiento (pipelines).
    - `PipelineStep`: Definición de pasos individuales dentro de una configuración.
    - `StepResult`: Registro de resultados detallados por cada paso ejecutado.
- **Enumerados de Estado**: `BatchStatus` y `DocumentStatus` para un control preciso del ciclo de vida del procesamiento.
- **Soporte JSON**: Implementación de `JsonDefaults` y robustez en `Metadata.GetValue<T>` para manejar `JsonElement` durante la deserialización.
- **Tests de Modelo**: Suite de pruebas unitarias que verifican la integridad de las relaciones y la correcta persistencia en formato JSON.

## [0.1.0-fase01] - 2026-01-02

### Añadido
- **Estructura de Solución Global**: Se ha creado `FlexiAI.sln` para unificar todos los proyectos en un único punto de gestión.
- **Arquitectura de Proyectos (.NET 10.0)**:
    - `FlexiAI.App` (WPF): Proyecto de interfaz de usuario principal.
    - `FlexiAI.Core` (Class Library): Contendrá la lógica de negocio y servicios core.
    - `FlexiAI.Abstractions` (Class Library): Definición de interfaces, contratos y modelos compartidos (siguiendo el principio de inversión de dependencias).
    - `FlexiAI.Infrastructure` (Class Library): Implementaciones concretas de persistencia y servicios externos.
    - `FlexiAI.Tests` (xUnit): Suite de pruebas unitarias e integración.
- **Directory.Build.props**: Archivo de configuración global para asegurar que todos los proyectos compartan la misma versión de .NET, habiliten `Nullable` y `ImplicitUsings`.
- **Organización de Carpetas**: Separación clara entre código fuente (`src/`) y pruebas (`tests/`).

### Cambiado
- **Modernización del Stack**: Se ha actualizado la base tecnológica a .NET 10.0.
- **Gestión de Dependencias**: Se han establecido referencias jerárquicas:
    - La UI y la Infraestructura dependen de Abstractions.
    - El Core depende de Abstractions para desacoplar la lógica de la implementación.

### Eliminado
- **Legacy**: Se ha borrado el archivo `snFlexiAI.slnx` y la carpeta `FlexiAI` antigua para evitar conflictos con la nueva arquitectura modular.

### Por qué de estos cambios
- **Productividad**: El uso de `Directory.Build.props` reduce la necesidad de configurar cada proyecto individualmente.
- **Escalabilidad**: El patrón de Abstractions permite cambiar implementaciones (ej. Repositorio Local vs Remoto) sin apenas modificar el Core.
- **Calidad**: La inclusión inmediata de un proyecto de Tests asegura que la validación sea parte del proceso de desarrollo desde el día 1.
