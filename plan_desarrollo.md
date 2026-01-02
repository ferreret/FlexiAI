# Plan de Desarrollo FlexiAI - WPF .NET

> **Documento de planificación paso a paso para la implementación de FlexiAI**
> 
> Cada fase genera una rama Git específica que permite verificar el progreso incremental.

---

## Índice

1. [Fase 1: Estructura Base del Proyecto](#fase-1-estructura-base-del-proyecto)
2. [Fase 2: Modelo de Datos Core](#fase-2-modelo-de-datos-core)
3. [Fase 3: Sistema de Repositorios](#fase-3-sistema-de-repositorios)
4. [Fase 4: Arquitectura de Plugins](#fase-4-arquitectura-de-plugins)
5. [Fase 5: Sistema de Pipeline](#fase-5-sistema-de-pipeline)
6. [Fase 6: Arquitectura de Scripting](#fase-6-arquitectura-de-scripting)
7. [Fase 7: Interfaz de Usuario Base](#fase-7-interfaz-de-usuario-base)
8. [Fase 8: Dashboard y Navegación](#fase-8-dashboard-y-navegación)
9. [Fase 9: Editor de Configuraciones (Pipeline Builder)](#fase-9-editor-de-configuraciones-pipeline-builder)
10. [Fase 10: Ventana de Proceso (Workstation)](#fase-10-ventana-de-proceso-workstation)
11. [Fase 11: Panel de Configuración Global](#fase-11-panel-de-configuración-global)
12. [Fase 12: Módulos de Proceso Base](#fase-12-módulos-de-proceso-base)
13. [Fase 13: Hot Folders](#fase-13-hot-folders)
14. [Fase 14: Reader Autónomo](#fase-14-reader-autónomo)
15. [Fase 15: Integración Final y Testing](#fase-15-integración-final-y-testing)

---

## Fase 1: Estructura Base del Proyecto

**Rama Git:** `v0.1_fase01_estructura-base`

### Objetivo
Crear la estructura inicial del proyecto WPF con la arquitectura de carpetas y proyectos necesarios.

### Tareas

- [x] **1.1** Crear solución Visual Studio `FlexiAI.sln`
- [x] **1.2** Crear proyecto principal WPF: `FlexiAI.App` (.NET 10)
- [x] **1.3** Crear proyecto de librerías core: `FlexiAI.Core`
- [x] **1.4** Crear proyecto de interfaces: `FlexiAI.Abstractions`
- [x] **1.5** Crear proyecto de infraestructura: `FlexiAI.Infrastructure`
- [x] **1.6** Crear proyecto de tests: `FlexiAI.Tests`
- [x] **1.7** Configurar referencias entre proyectos
- [x] **1.8** Añadir archivo `.gitignore` apropiado para .NET
- [x] **1.9** Configurar `Directory.Build.props` para propiedades comunes

### Estructura de Carpetas Propuesta
```
FlexiAI/
├── src/
│   ├── FlexiAI.App/           # Proyecto WPF principal
│   ├── FlexiAI.Core/          # Lógica de negocio
│   ├── FlexiAI.Abstractions/  # Interfaces y contratos
│   ├── FlexiAI.Infrastructure/ # Implementaciones de repositorios
│   └── FlexiAI.Plugins/       # Módulos de proceso
├── tests/
│   └── FlexiAI.Tests/
└── FlexiAI.sln
```

### Verificación
- [x] La solución compila sin errores
- [x] Todos los proyectos están correctamente referenciados
- [x] Se puede ejecutar la aplicación WPF vacía

---

## Fase 2: Modelo de Datos Core

**Rama Git:** `v0.1_fase02_modelo-datos`

### Objetivo
Definir las entidades principales del dominio: Lotes, Documentos, Configuraciones y sus estados.

### Tareas

- [x] **2.1** Crear entidad `Batch` (Lote)
  - Propiedades: Id, Nombre, FechaCreación, Estado, Documentos, Metadatos
- [x] **2.2** Crear entidad `Document` (Documento)
  - Propiedades: Id, Nombre, Tipo (PDF/JPG/TIFF), Ruta, Estado, Metadatos, ResultadosPasos
- [x] **2.3** Crear enumeración `BatchStatus`
  - Valores: Pendiente, EnProceso, Completado, Error, Pausado
- [x] **2.4** Crear enumeración `DocumentStatus`
  - Valores: Pendiente, EnProceso, Completado, Error, Omitido
- [x] **2.5** Crear entidad `Configuration` (Configuración de Pipeline)
  - Propiedades: Id, Nombre, Descripción, Steps (Lista ordenada), FechaModificación
- [x] **2.6** Crear entidad `PipelineStep`
  - Propiedades: Id, Orden, ModuleId, NombrePaso, Configuración (JSON), ScriptPreExecute
- [x] **2.7** Crear entidad `StepResult`
  - Propiedades: StepId, FechaEjecución, Estado, Datos, Errores
- [x] **2.8** Crear clase `Metadata` (diccionario tipado para metadatos)
- [x] **2.9** Implementar serialización JSON con System.Text.Json
- [x] **2.10** Crear tests unitarios para las entidades

### Verificación
- [x] Las entidades se serializan/deserializan correctamente a JSON
- [x] Los tests unitarios pasan
- [x] Las relaciones entre entidades son coherentes

---

## Fase 3: Sistema de Repositorios

**Rama Git:** `v0.1_fase03_repositorios`

### Objetivo
Implementar el patrón Repository para desacoplar el almacenamiento de la lógica de negocio.

### Tareas

- [x] **3.1** Crear interfaz `IConfigurationRepository`
  - Métodos: GetAll, GetById, Save, Delete, Exists
- [x] **3.2** Crear interfaz `IBatchRepository`
  - Métodos: GetAll, GetById, GetPending, Save, Delete, UpdateStatus
- [x] **3.3** Crear interfaz `IDocumentRepository`
  - Métodos: GetByBatchId, GetById, Save, Delete, GetBinary, SaveBinary
- [x] **3.4** Implementar `FileSystemConfigurationRepository`
  - Lectura/escritura de configuraciones JSON desde ruta local/red
- [x] **3.5** Implementar `FileSystemBatchRepository`
  - Gestión de lotes en sistema de archivos
- [x] **3.6** Implementar `FileSystemDocumentRepository`
  - Gestión de documentos y binarios
- [x] **3.7** Crear interfaz `IRemoteRepository<T>` para repositorios remotos
- [x] **3.8** Implementar `HttpConfigurationRepository`
  - Carga de configuraciones desde API REST
- [x] **3.9** Implementar `HttpBatchRepository`
  - Gestión de lotes vía HTTP
- [x] **3.10** Crear `RepositoryFactory` para instanciar repositorios según configuración
- [x] **3.11** Configurar Dependency Injection en el proyecto principal
- [x] **3.12** Crear tests de integración para repositorios locales

### Verificación
- [x] Los repositorios FileSystem leen/escriben correctamente
- [x] Los repositorios HTTP se conectan a endpoints mock (firmas implementadas)
- [x] El factory devuelve el repositorio correcto según configuración
- [x] Los tests de integración pasan

---

## Fase 4: Arquitectura de Plugins

**Rama Git:** `v0.1_fase04_plugins`

### Objetivo
Crear el sistema de plugins modular para cargar módulos de procesamiento dinámicamente.

### Tareas

- [x] **4.1** Crear interfaz `IProcessModule`
  - Métodos: Initialize, Process, GetConfigurationSchema, Validate
  - Propiedades: Id, Name, Description, Version, Icon
- [x] **4.2** Crear clase abstracta `ProcessModuleBase` con implementación común
- [x] **4.3** Crear interfaz `IModuleContext`
  - Acceso a: Documento actual, Lote, Resultados anteriores, Logger
- [x] **4.4** Crear `ModuleConfiguration` para parámetros de cada módulo
- [x] **4.5** Definir atributo `[ExportModule]` para marcar módulos exportables
- [x] **4.6** Implementar `PluginLoader` usando Reflexión
  - Escaneo de assemblies en carpeta de plugins
  - Carga dinámica de módulos
- [x] **4.7** Crear `ModuleRegistry` para registro centralizado de módulos
- [x] **4.8** Implementar sistema de dependencias entre módulos
- [x] **4.9** Crear `PluginHost` para aislar ejecución de plugins
- [x] **4.10** Crear tests unitarios para el sistema de plugins

### Verificación
- [x] Los módulos se descubren y cargan automáticamente
- [x] El registry lista todos los módulos disponibles
- [x] Los módulos se pueden instanciar y configurar
- [x] Los tests pasan

---

## Fase 5: Sistema de Pipeline

**Rama Git:** `v0.1_fase05_pipeline`

### Objetivo
Implementar el motor de ejecución de pipelines que orquesta los pasos de procesamiento.

### Tareas

- [x] **5.1** Crear interfaz `IPipelineEngine`
  - Métodos: Execute, Pause, Resume, Cancel
- [x] **5.2** Implementar `PipelineEngine`
  - Ejecución secuencial de pasos
  - Gestión de estado del pipeline
- [x] **5.3** Crear `PipelineContext`
  - Almacén de datos compartidos entre pasos
  - Acceso a resultados de pasos anteriores
- [x] **5.4** Implementar sistema de eventos del pipeline
  - OnPipelineStart, OnPipelineEnd
  - OnStepStart, OnStepEnd
  - OnError
- [x] **5.5** Crear `StepExecutor` para ejecutar pasos individuales (Integrado)
- [x] **5.6** Implementar manejo de errores y recuperación
  - Retry configurable (Pendiente refinamiento en Fase 6)
  - Skip on error
  - Abort on error
- [x] **5.7** Crear `PipelineResult` con resultado consolidado
- [x] **5.8** Implementar logging detallado de ejecución
- [x] **5.9** Crear `BatchProcessor` para procesar lotes completos
- [x] **5.10** Implementar procesamiento paralelo opcional de documentos
- [x] **5.11** Crear tests unitarios del pipeline

### Verificación
- [x] El pipeline ejecuta pasos en orden correcto
- [x] Los eventos se disparan apropiadamente
- [x] Los errores se manejan según configuración
- [x] El procesamiento de lotes funciona correctamente
- [x] Los tests pasan

---

## Fase 6: Arquitectura de Scripting

**Rama Git:** `v0.1_fase06_scripting`

### Objetivo
Implementar el sistema de scripting con Roslyn para control de flujo y hooks.

### Tareas

- [ ] **6.1** Añadir dependencia de Microsoft.CodeAnalysis.CSharp.Scripting
- [ ] **6.2** Crear interfaz `IScriptEngine`
  - Métodos: Compile, Execute, Validate
- [ ] **6.3** Implementar `RoslynScriptEngine`
  - Compilación y ejecución de scripts C#
  - Cache de scripts compilados
- [ ] **6.4** Crear `ScriptContext` con variables disponibles para scripts
  - Acceso a: Document, Batch, PreviousResults, Metadata
- [ ] **6.5** Implementar `OnStepPreExecute` script evaluator
  - Retorno booleano para control de ejecución
- [ ] **6.6** Implementar hooks generales:
  - OnBatchLoad
  - OnDocumentLoad
  - OnPipelineStart
  - OnPipelineEnd
  - OnBatchRelease
- [ ] **6.7** Crear editor de scripts con syntax highlighting
- [ ] **6.8** Implementar validación de scripts en tiempo real
- [ ] **6.9** Crear biblioteca de funciones auxiliares para scripts
- [ ] **6.10** Implementar sandboxing básico para scripts
- [ ] **6.11** Crear tests unitarios para el motor de scripts

### Verificación
- [ ] Los scripts se compilan y ejecutan correctamente
- [ ] OnStepPreExecute controla la ejecución de pasos
- [ ] Los hooks se invocan en los momentos correctos
- [ ] La validación detecta errores de sintaxis
- [ ] Los tests pasan

---

## Fase 7: Interfaz de Usuario Base

**Rama Git:** `v0.1_fase07_ui-base`

### Objetivo
Establecer la infraestructura MVVM y el sistema de temas de la aplicación.

### Tareas

- [ ] **7.1** Configurar patrón MVVM
  - Crear `ViewModelBase` con INotifyPropertyChanged
  - Crear `RelayCommand` / `AsyncRelayCommand`
- [ ] **7.2** Implementar `INavigationService` para navegación entre vistas
- [ ] **7.3** Crear `IDialogService` para diálogos modales
- [ ] **7.4** Implementar sistema de temas Light/Dark
  - Crear ResourceDictionary para cada tema
  - Crear `ThemeManager` para cambio dinámico
- [ ] **7.5** Definir paleta de colores y acentos
  - Colores primarios, secundarios, fondos, texto
  - Sistema de acentos configurables
- [ ] **7.6** Crear estilos base para controles WPF
  - Buttons, TextBox, ComboBox, ListBox, etc.
- [ ] **7.7** Crear controles personalizados comunes
  - LoadingSpinner
  - StatusBadge
  - IconButton
- [ ] **7.8** Implementar `MainWindow` con layout base
  - Barra de título personalizada
  - Menú principal
  - Área de contenido
  - Barra de estado
- [ ] **7.9** Configurar Dependency Injection para ViewModels
- [ ] **7.10** Crear tests de UI básicos

### Verificación
- [ ] La aplicación muestra la ventana principal con estilos aplicados
- [ ] El cambio de tema funciona correctamente
- [ ] La navegación entre vistas vacías funciona
- [ ] Los controles personalizados se renderizan correctamente

---

## Fase 8: Dashboard y Navegación

**Rama Git:** `v0.1_fase08_dashboard`

### Objetivo
Implementar el Dashboard principal y el sistema de navegación de la aplicación.

### Tareas

- [ ] **8.1** Crear `DashboardView` y `DashboardViewModel`
- [ ] **8.2** Implementar panel de estadísticas
  - Lotes pendientes, procesados, con error
  - Documentos totales procesados
  - Gráfico de actividad reciente
- [ ] **8.3** Crear lista de lotes recientes
  - Vista resumida con estado
  - Acceso rápido a procesar
- [ ] **8.4** Crear accesos directos a funciones principales
  - Nuevo lote
  - Abrir configuraciones
  - Configuración global
- [ ] **8.5** Implementar menú de navegación lateral
  - Dashboard
  - Lotes
  - Configuraciones
  - Hot Folders
  - Configuración
- [ ] **8.6** Crear `BatchListView` y `BatchListViewModel`
  - Lista filtrable de lotes
  - Acciones: Abrir, Eliminar, Procesar
- [ ] **8.7** Crear `ConfigurationListView` y `ConfigurationListViewModel`
  - Lista de configuraciones disponibles
  - Acciones: Editar, Duplicar, Eliminar
- [ ] **8.8** Implementar breadcrumb de navegación
- [ ] **8.9** Añadir notificaciones toast para feedback al usuario
- [ ] **8.10** Crear tests de integración de navegación

### Verificación
- [ ] El dashboard muestra estadísticas correctas
- [ ] La navegación entre secciones funciona
- [ ] Las listas cargan datos del repositorio
- [ ] Las acciones sobre lotes/configuraciones funcionan

---

## Fase 9: Editor de Configuraciones (Pipeline Builder)

**Rama Git:** `v0.1_fase09_pipeline-builder`

### Objetivo
Crear el editor visual para construir y configurar pipelines de procesamiento.

### Tareas

- [ ] **9.1** Crear `PipelineBuilderView` y `PipelineBuilderViewModel`
- [ ] **9.2** Implementar Toolbox de Módulos (panel izquierdo)
  - Lista de módulos disponibles con iconos
  - Agrupación por categoría
  - Búsqueda/filtro
- [ ] **9.3** Implementar Canvas de Flujo (panel central)
  - Representación visual de pasos
  - Conexiones entre pasos
  - Indicadores de orden
- [ ] **9.4** Implementar Drag & Drop
  - Arrastrar módulos desde Toolbox al Canvas
  - Reordenar pasos arrastrando
  - Eliminar pasos (tecla Delete o arrastrar fuera)
- [ ] **9.5** Crear Panel de Propiedades (panel derecho)
  - Se activa al seleccionar un paso
  - Muestra configuración específica del módulo
- [ ] **9.6** Implementar editor de configuración dinámico
  - Genera controles según schema del módulo
  - Validación en tiempo real
- [ ] **9.7** Integrar editor de script para OnStepPreExecute
  - Syntax highlighting para C#
  - Botón de validar script
- [ ] **9.8** Crear formulario de propiedades generales
  - Nombre de la configuración
  - Descripción
  - Hooks generales
- [ ] **9.9** Implementar guardado/carga de configuraciones
- [ ] **9.10** Añadir funcionalidad de duplicar paso
- [ ] **9.11** Implementar deshacer/rehacer (Undo/Redo)
- [ ] **9.12** Crear tests de UI para el editor

### Verificación
- [ ] Se pueden añadir módulos arrastrando
- [ ] Los pasos se reordenan correctamente
- [ ] Las propiedades de cada paso se guardan
- [ ] Los scripts se editan y validan
- [ ] Las configuraciones se persisten correctamente

---

## Fase 10: Ventana de Proceso (Workstation)

**Rama Git:** `v0.1_fase10_workstation`

### Objetivo
Implementar la ventana de procesamiento interactivo de documentos con Vintasoft.

### Tareas

- [ ] **10.1** Integrar Vintasoft Imaging .NET SDK
  - Añadir licencia
  - Configurar referencias
- [ ] **10.2** Crear `WorkstationView` y `WorkstationViewModel`
- [ ] **10.3** Implementar panel central con ImageViewer
  - Visualización de documentos PDF/JPG/TIFF
  - Zoom, pan, rotación
  - Navegación entre páginas
- [ ] **10.4** Implementar ThumbnailViewer (panel izquierdo)
  - Miniaturas de todos los documentos del lote
  - Indicador de estado por documento
  - Selección de documento activo
- [ ] **10.5** Crear barra de herramientas de imagen
  - Zoom in/out/fit
  - Rotar 90°/180°
  - Anterior/Siguiente documento
- [ ] **10.6** Implementar Panel de Resultados dinámico (panel derecho)
  - Acordeón con resultados por paso
  - Visualización de datos según tipo de resultado
- [ ] **10.7** Crear visualizador de resultados de Barcode
  - Lista de códigos detectados
  - Overlay en imagen
- [ ] **10.8** Crear visualizador de resultados genérico (JSON)
- [ ] **10.9** Implementar controles de procesamiento
  - Botón Procesar Lote
  - Botón Procesar Documento
  - Indicador de progreso
- [ ] **10.10** Añadir panel de metadatos del documento
- [ ] **10.11** Implementar edición manual de metadatos
- [ ] **10.12** Crear tests de integración con Vintasoft

### Verificación
- [ ] Los documentos se visualizan correctamente
- [ ] Las miniaturas reflejan el estado
- [ ] Los resultados de procesamiento se muestran
- [ ] Los controles de imagen funcionan
- [ ] El procesamiento interactivo funciona

---

## Fase 11: Panel de Configuración Global

**Rama Git:** `v0.1_fase11_configuracion-global`

### Objetivo
Crear el panel de configuración del entorno de ejecución de la aplicación.

### Tareas

- [ ] **11.1** Crear `SettingsView` y `SettingsViewModel`
- [ ] **11.2** Implementar sección Ubicación de Configuraciones
  - Selector: Local / Remoto
  - Campo de ruta (FileDialog para local)
  - Campo de URL (para remoto)
- [ ] **11.3** Implementar sección Ubicación de Lotes
  - Selector: Local / Remoto
  - Campo de ruta/URL
- [ ] **11.4** Implementar sección Credenciales
  - Campos condicionalmente visibles si Remoto
  - Usuario / Password
  - Token de acceso
  - Guardar de forma segura (ProtectedData)
- [ ] **11.5** Implementar sección Apariencia
  - Selector de tema: Light / Dark / System
  - Selector de color de acento
- [ ] **11.6** Implementar sección Avanzado
  - Ruta de logs
  - Nivel de logging
  - Ruta de plugins
- [ ] **11.7** Crear `AppSettings` como modelo de configuración
- [ ] **11.8** Implementar persistencia de configuración
  - Guardar en JSON local
  - Migración de versiones
- [ ] **11.9** Crear validación de conexión a repositorios remotos
  - Botón "Probar conexión"
- [ ] **11.10** Implementar aplicación de cambios sin reinicio
- [ ] **11.11** Crear tests unitarios de configuración

### Verificación
- [ ] Los cambios de configuración se guardan
- [ ] Los repositorios cambian según configuración
- [ ] Las credenciales se almacenan de forma segura
- [ ] La prueba de conexión funciona
- [ ] Los temas se aplican correctamente

---

## Fase 12: Módulos de Proceso Base

**Rama Git:** `v0.1_fase12_modulos-base`

### Objetivo
Implementar los módulos de procesamiento principales del sistema.

### Tareas

- [ ] **12.1** Implementar módulo **Barcode Reader**
  - Integración con Vintasoft Barcode SDK
  - Configuración: tipos de código, dirección de escaneo
  - Resultado: lista de códigos con posición
- [ ] **12.2** Implementar módulo **Image Cleanup**
  - Desrotación automática
  - Limpieza de ruido
  - Recorte de bordes
  - Configuración de parámetros
- [ ] **12.3** Implementar módulo **OCR** (preparación)
  - Interfaz para integración OCR
  - Stub/mock para pruebas
  - Configuración: idioma, área de escaneo
- [ ] **12.4** Implementar módulo **Data Export**
  - Exportación a CSV
  - Exportación a XML
  - Configuración: campos a exportar, ruta destino
- [ ] **12.5** Implementar módulo **API / Webhook Connector**
  - Configuración de Endpoint URL
  - Métodos: GET, POST
  - Autenticación: Bearer, API Key, Basic
  - Mapeo de payload (Request)
  - Mapeo de respuesta (Response)
  - Timeout y reintentos
- [ ] **12.6** Crear esquemas de configuración JSON para cada módulo
- [ ] **12.7** Crear iconos para cada módulo
- [ ] **12.8** Registrar módulos en el PluginRegistry
- [ ] **12.9** Crear tests unitarios para cada módulo
- [ ] **12.10** Crear tests de integración del Webhook Connector

### Verificación
- [ ] Cada módulo aparece en el Toolbox
- [ ] Los módulos se configuran correctamente
- [ ] Los módulos procesan documentos correctamente
- [ ] El Webhook Connector se comunica con APIs externas
- [ ] Los tests pasan

---

## Fase 13: Hot Folders

**Rama Git:** `v0.1_fase13_hot-folders`

### Objetivo
Implementar el sistema de monitorización de carpetas para ingesta automática.

### Tareas

- [ ] **13.1** Crear entidad `HotFolderConfiguration`
  - Ruta de carpeta
  - Configuración de pipeline asociada
  - Intervalo de polling
  - Estrategia de agrupación
- [ ] **13.2** Implementar `IFolderWatcher`
  - FileSystemWatcher wrapper
  - Manejo de eventos de archivos
- [ ] **13.3** Implementar `HotFolderService`
  - Gestión de múltiples carpetas monitoreadas
  - Creación automática de lotes
- [ ] **13.4** Implementar estrategias de agrupación
  - Por carpeta
  - Por patrón de nombre
  - Por intervalo de tiempo
  - Un documento por lote
- [ ] **13.5** Crear `HotFoldersView` y `HotFoldersViewModel`
  - Lista de Hot Folders configurados
  - Estado de monitorización
- [ ] **13.6** Crear diálogo de configuración de Hot Folder
  - Selección de carpeta
  - Selección de configuración
  - Parámetros de agrupación
  - Polling interval
- [ ] **13.7** Implementar inicio/parada de monitorización
- [ ] **13.8** Añadir indicadores de actividad en UI
- [ ] **13.9** Implementar logging de eventos de Hot Folders
- [ ] **13.10** Crear tests de integración

### Verificación
- [ ] Las carpetas se monitorizan correctamente
- [ ] Los archivos nuevos generan lotes automáticamente
- [ ] Las estrategias de agrupación funcionan
- [ ] La UI refleja el estado de monitorización

---

## Fase 14: Reader Autónomo

**Rama Git:** `v0.1_fase14_reader-autonomo`

### Objetivo
Implementar el servicio de procesamiento desatendido en background.

### Tareas

- [ ] **14.1** Crear proyecto `FlexiAI.Reader` (Console App / Windows Service)
- [ ] **14.2** Implementar carga de configuración global
  - Conexión al repositorio configurado
  - Credenciales de acceso
- [ ] **14.3** Implementar `ReaderService`
  - Bucle de polling de lotes pendientes
  - Toma de lotes para procesamiento
- [ ] **14.4** Implementar locking de lotes
  - Evitar procesamiento duplicado por múltiples instancias
- [ ] **14.5** Integrar PipelineEngine
  - Ejecución del pipeline completo
  - Gestión de scripts OnStepPreExecute
- [ ] **14.6** Implementar manejo de errores robusto
  - Reintentos configurables
  - Marcado de lotes con error
  - Notificaciones (opcional)
- [ ] **14.7** Implementar logging detallado
  - Log por lote procesado
  - Métricas de rendimiento
- [ ] **14.8** Crear configuración via archivo JSON
  - Intervalo de polling
  - Número de workers paralelos
  - Repositorio a utilizar
- [ ] **14.9** Implementar graceful shutdown
- [ ] **14.10** Crear instalador como Windows Service (opcional)
- [ ] **14.11** Crear tests de integración del Reader

### Verificación
- [ ] El Reader se conecta al repositorio configurado
- [ ] Los lotes pendientes se procesan automáticamente
- [ ] El pipeline se ejecuta correctamente
- [ ] Los errores se manejan apropiadamente
- [ ] El servicio puede detenerse limpiamente

---

## Fase 15: Integración Final y Testing

**Rama Git:** `v0.1_fase15_integracion-final`

### Objetivo
Integrar todos los componentes, realizar testing completo y preparar para release.

### Tareas

- [ ] **15.1** Revisión de integración entre componentes
  - Verificar flujos end-to-end
  - Corregir problemas de integración
- [ ] **15.2** Implementar tests end-to-end
  - Escenario completo: crear lote → procesar → exportar
  - Escenario Hot Folder → Reader Autónomo
- [ ] **15.3** Optimización de rendimiento
  - Profiling de operaciones lentas
  - Optimización de carga de imágenes
  - Cache donde sea necesario
- [ ] **15.4** Revisión de UX
  - Feedback de carga y progreso
  - Mensajes de error claros
  - Tooltips y ayudas
- [ ] **15.5** Documentación de usuario
  - Manual de usuario
  - Guía de configuración de pipelines
  - FAQ
- [ ] **15.6** Documentación técnica
  - API de plugins
  - Guía de desarrollo de módulos
  - Arquitectura del sistema
- [ ] **15.7** Configuración de build de release
  - Configurar publish profiles
  - Firmar assemblies (opcional)
- [ ] **15.8** Crear instalador
  - WiX o InnoSetup
  - Prerequisitos (.NET 10 runtime)
- [ ] **15.9** Pruebas de instalación limpia
- [ ] **15.10** Preparar notas de release
- [ ] **15.11** Merge a rama principal

### Verificación
- [ ] Todos los tests pasan
- [ ] La aplicación funciona en instalación limpia
- [ ] La documentación está completa
- [ ] El instalador funciona correctamente
- [ ] La rama se puede mergear sin conflictos

---

## Resumen de Ramas Git

| Fase | Rama | Descripción |
|------|------|-------------|
| 1 | `v0.1_fase01_estructura-base` | Estructura inicial del proyecto |
| 2 | `v0.1_fase02_modelo-datos` | Entidades del dominio |
| 3 | `v0.1_fase03_repositorios` | Patrón Repository |
| 4 | `v0.1_fase04_plugins` | Sistema de plugins |
| 5 | `v0.1_fase05_pipeline` | Motor de ejecución |
| 6 | `v0.1_fase06_scripting` | Sistema de scripting Roslyn |
| 7 | `v0.1_fase07_ui-base` | MVVM y temas |
| 8 | `v0.1_fase08_dashboard` | Dashboard y navegación |
| 9 | `v0.1_fase09_pipeline-builder` | Editor visual de pipelines |
| 10 | `v0.1_fase10_workstation` | Ventana de procesamiento |
| 11 | `v0.1_fase11_configuracion-global` | Configuración de entorno |
| 12 | `v0.1_fase12_modulos-base` | Módulos de procesamiento |
| 13 | `v0.1_fase13_hot-folders` | Monitorización de carpetas |
| 14 | `v0.1_fase14_reader-autonomo` | Servicio desatendido |
| 15 | `v0.1_fase15_integracion-final` | Testing e integración |

---

## Dependencias entre Fases

```mermaid
graph TD
    F1[Fase 1: Estructura Base] --> F2[Fase 2: Modelo de Datos]
    F2 --> F3[Fase 3: Repositorios]
    F2 --> F4[Fase 4: Plugins]
    F3 --> F5[Fase 5: Pipeline]
    F4 --> F5
    F5 --> F6[Fase 6: Scripting]
    F1 --> F7[Fase 7: UI Base]
    F7 --> F8[Fase 8: Dashboard]
    F3 --> F8
    F8 --> F9[Fase 9: Pipeline Builder]
    F4 --> F9
    F6 --> F9
    F8 --> F10[Fase 10: Workstation]
    F5 --> F10
    F8 --> F11[Fase 11: Config Global]
    F3 --> F11
    F4 --> F12[Fase 12: Módulos Base]
    F5 --> F12
    F3 --> F13[Fase 13: Hot Folders]
    F5 --> F13
    F5 --> F14[Fase 14: Reader Autónomo]
    F6 --> F14
    F3 --> F14
    F12 --> F15[Fase 15: Integración]
    F13 --> F15
    F14 --> F15
    F10 --> F15
    F11 --> F15
```

---

## Notas Importantes

> [!IMPORTANT]
> Cada fase debe completarse y verificarse antes de pasar a la siguiente. Hacer commit y push de la rama correspondiente al finalizar cada fase.

> [!TIP]
> Las fases 7-11 (UI) pueden desarrollarse en paralelo con las fases 4-6 (Core) si hay múltiples desarrolladores.

> [!WARNING]
> Las licencias de Vintasoft deben estar disponibles antes de comenzar las fases 10 y 12.
