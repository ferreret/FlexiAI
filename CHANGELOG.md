# Changelog - FlexiAI

Todos los cambios notables en este proyecto serán documentados en este archivo.

El formato se basa en [Keep a Changelog](https://keepachangelog.com/en/1.0.0/) y este proyecto se adhiere a [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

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
