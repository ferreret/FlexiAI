# **Especificación de Requisitos: FlexiAI (WPF .NET)**

## **1\. Visión General**

Desarrollar una aplicación de escritorio WPF (Windows Presentation Foundation) en C\# llamada FlexiAI.  
El objetivo es la ingesta, procesamiento y visualización de lotes de documentos (PDF, JPG, TIFF). La aplicación soporta dos modos de operación:

1. **Interactivo:** Mediante interfaz gráfica (Procesamiento manual de lotes).  
2. **Desatendido:** Procesamiento en background mediante un **Reader Autónomo**.

## **2\. Stack Tecnológico y Dependencias**

* **Framework:** .NET 10\.  
* **Patrón de Diseño:** MVVM (Model-View-ViewModel).  
* **Arquitectura de Plugins:** Sistema modular (MEF o Dependency Injection) para cargar módulos de procesamiento dinámicamente.  
* **Librerías Core:**  
  * **Vintasoft Imaging .NET SDK:** Gestión de visualización y manipulación.  
  * **Vintasoft Barcode .NET SDK:** Módulo base de lectura de códigos.  
  * **System.Text.Json:** Serialización.  
  * **Roslyn (Microsoft.CodeAnalysis):** Scripting avanzado.

## **3\. Modelo de Datos: Repositorios y Pipelines**

El sistema debe desacoplar la lógica de negocio del almacenamiento físico mediante el patrón **Repository**. Tanto las Configuraciones como los Lotes pueden residir en diferentes ubicaciones (Local o Remota).

### **A. Abstracción de Almacenamiento (Repositorios)**

* **Repositorio de Configuraciones:**  
  * Interfaz: IConfigurationRepository.  
  * Implementaciones requeridas:  
    * *FileSystem (Local/Red):* Carga archivos JSON de una ruta física.  
    * *Remote (HTTP/Cloud):* Carga configuraciones desde una API o servicio remoto.  
* **Repositorio de Lotes:**  
  * Interfaz: IBatchRepository.  
  * Capacidad para leer/escribir metadatos y binarios (imágenes) en local o remoto.

### **B. Módulos de Proceso (Plugins)**

* El sistema debe definir una interfaz común (ej. IProcessModule) que permita implementar diversas lógicas.  
* **Módulos Base:**  
  * **Barcode Reader:** Lee códigos de barra (basado en Vintasoft).  
  * **Image Cleanup:** Desrotar, limpiar ruido, recortar.  
  * **OCR:** Reconocimiento óptico de caracteres.  
  * **Data Export:** Salida de datos a CSV/XML/DB.  
  * **API / Webhook Connector (Nuevo):** Módulo genérico para invocar servicios externos REST (n8n, Zapier, APIs propias).  
* **Capacidad:** El sistema debe permitir registrar nuevos módulos en el futuro sin recompilar el núcleo.

### **C. Configuración del Pipeline**

Una **Configuración** ya no define "un proceso", sino una **Lista Ordenada de Pasos (Steps)**.

* **Multi-Instancia:** Se puede añadir el mismo módulo varias veces en el mismo flujo (ej. *Leer Barcode* \-\> *Llamada API n8n* \-\> *Exportar*).  
* **Configuración por Paso:** Cada paso en el pipeline tiene su propia configuración independiente.

### **D. Lote (Batch) y Documentos**

* Mantienen la jerarquía y estados definidos anteriormente. Almacenan el resultado de ejecución de cada paso del pipeline en sus metadatos.

## **4\. Arquitectura de Scripting y Control de Flujo**

Se añaden hooks específicos para el control granular del pipeline.

* **Entry Point Condicional (Por Paso):**  
  * Cada paso del pipeline tiene una propiedad de script: **OnStepPreExecute**.  
  * **Función:** Evaluar si el módulo debe ejecutarse para el documento/lote actual.  
  * **Retorno:** Booleano (true: ejecutar módulo, false: saltar módulo).  
  * *Ejemplo:* "Si el paso anterior detectó un tipo de documento 'Factura', ejecutar ahora el módulo OCR. Si no, saltar".  
* **Hooks Generales (Ya definidos):**  
  * *OnBatchLoad / OnDocumentLoad*.  
  * *OnPipelineStart / OnPipelineEnd*.  
  * *OnBatchRelease*.

## **5\. Interfaz de Usuario (UI/UX)**

### **A. Estilo Visual**

* **Moderno y Elegante:** Soporte completo de temas Light/Dark, Acentos de color, y controles estilizados (ver versiones anteriores).

### **B. Ventana Principal y Gestión**

* Mantiene el Dashboard, Gestión de Lotes y Herramientas de Administración definidos previamente.

### **C. Editor de Configuraciones (Pipeline Builder)**

Interfaz visual renovada para construir el flujo de trabajo:

* **Toolbox de Módulos:** Lista lateral con los módulos disponibles (Barcode, OCR, Cleanup, **Webhook Connector**, etc.).  
* **Canvas de Flujo:** Zona donde se arrastran los módulos (Drag & Drop) para crear la secuencia ordenada.  
* **Configuración del Paso:** Al seleccionar un módulo en el flujo, se abre un panel de propiedades:  
  * Parámetros específicos del módulo (ej. URL del Webhook, Headers).  
  * **Editor de Script Condicional:** Área de código para escribir el OnStepPreExecute.

### **D. Ventana de Proceso (Workstation)**

* **Panel Central:** ImageViewer y ThumbnailViewer (Vintasoft).  
* **Panel de Resultados (Derecho):**  
  * Debe ser dinámico. Muestra los resultados agrupados por cada módulo ejecutado.  
  * Ejemplo: Acordeón con "Paso 1: Barcode", "Paso 2: n8n Enrichment (JSON devuelto)".

### **E. Diálogo de Configuración de Hot Folders**

* Mantiene la configuración de monitorización, polling y estrategias de agrupación definidas anteriormente.

### **F. Panel de Configuración Global (Settings)**

Nuevo panel accesible desde el menú principal para configurar el entorno de ejecución:

* **Ubicación de Configuraciones:**  
  * Selector de Tipo: *Local* o *Remoto*.  
  * Campo de Ruta/URL: Path a la carpeta local o Endpoint del servicio remoto.  
* **Ubicación de Lotes (Batch Repository):**  
  * Selector de Tipo: *Local* o *Remoto*.  
  * Campo de Ruta/URL: Define dónde se leerán y guardarán los lotes.  
  * *Nota:* Esto permite que diferentes instancias de FlexiAI (o el Reader Autónomo) compartan el mismo pool de trabajo si apuntan a una ruta de red compartida o servicio remoto.  
* **Credenciales (Opcional):** Si se selecciona *Remoto*, campos para Usuario/Password o Token de acceso.

## **6\. Especificación de Módulos Clave**

### **A. Barcode Reader**

* Implementar IProcessModule usando Vintasoft SDK.  
* Parametrizable (Tipos de código, Dirección).

### **B. API / Webhook Connector (Integración n8n)**

* **Objetivo:** Permitir que FlexiAI delegue lógica compleja a flujos externos (ej. n8n) y recupere el resultado.  
* **Configuración del Paso:**  
  * **Endpoint URL:** Dirección del Webhook (POST/GET).  
  * **Método de Autenticación:** Bearer Token, API Key o Basic Auth.  
  * **Mapeo de Payload (Request):** Definición visual o JSON de qué datos enviar.  
    * Opción para enviar Metadatos del Documento.  
    * Opción para enviar el contenido del archivo (Base64 o Multipart).  
  * **Mapeo de Respuesta (Response):**  
    * Capacidad para parsear el JSON de respuesta.  
    * Mapear campos del JSON recibido a metadatos internos del documento (ej. response.data.invoiceTotal \-\> Doc.Metadata\["Total"\]).  
* **Timeout & Retry:** Configuración de tiempo de espera y número de reintentos en caso de fallo de red.

## **7\. Reader Autónomo (Desatendido)**

* El servicio carga la Configuración y **recorre secuencialmente el Pipeline**.  
* **Conectividad:** Al iniciar, debe leer la "Configuración Global" para saber a qué repositorio remoto o local conectarse para buscar trabajo y guardar resultados.  
* Para cada paso del pipeline:  
  1. Ejecuta el script OnStepPreExecute.  
  2. Si devuelve true, instancia el módulo y procesa el documento.  
  3. Almacena el resultado en el objeto Documento.  
  4. Pasa al siguiente paso.