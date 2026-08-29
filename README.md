# G Task Management — Desktop App

> Aplicación de escritorio en **WPF / .NET 10** para gestión colaborativa de proyectos y tareas: autenticación con refresh automático, invitaciones, notificaciones y adjuntos, sobre una arquitectura en capas al estilo Clean Architecture.

Este proyecto es una muestra de cómo construyo software de escritorio en .NET de forma profesional: separación de responsabilidades en capas independientes, MVVM real (no code-behind), manejo seguro de credenciales con las APIs nativas de Windows, y una capa de comunicación HTTP con recuperación automática de sesión — no solo una pantalla bonita conectada a un CRUD.

![Vista de proyectos](docs/screenshots/proyectos.png)

**Stack:** C# · .NET 10 · WPF · CommunityToolkit.Mvvm · Microsoft.Extensions.Hosting (DI) · Serilog · System.Text.Json · Windows DPAPI

---

## Instalación y puesta en marcha desde cero

### Requisitos previos

- **Windows 10/11** (la app usa WPF y APIs de Windows, como DPAPI para cifrado local).
- **.NET SDK 10.0** o superior — [descargar aquí](https://dotnet.microsoft.com/download).
  Verifica tu versión instalada con:
  ```powershell
  dotnet --version
  ```
- Una instancia del **backend/API** de Task Management corriendo y accesible (ver sección [Conexión con el backend](#conexión-con-el-backend)).

### Clonar y restaurar dependencias

```powershell
git clone <url-del-repositorio> desktop-app
cd desktop-app
dotnet restore TaskManagement.Desktop.slnx
```

### Configurar la URL del backend

Antes de ejecutar, edita `src/TaskManagement.Desktop/appsettings.json` y ajusta `ApiBaseUrl` a la URL donde corre tu API:

```json
{
  "ApiBaseUrl": "http://localhost:5023"
}
```

### Compilar y ejecutar

```powershell
dotnet build TaskManagement.Desktop.slnx

dotnet run --project src/TaskManagement.Desktop/TaskManagement.Desktop.csproj
```

También puedes abrir `TaskManagement.Desktop.slnx` directamente con Visual Studio 2022+ (o cualquier IDE compatible con `.slnx`) y ejecutar el proyecto `TaskManagement.Desktop` como *startup project*.

### Logs

La aplicación escribe logs diarios (Serilog) en `src/TaskManagement.Desktop/logs/log-YYYYMMDD.txt`, útil para diagnosticar problemas de arranque o de conexión con la API.

---

## Arquitectura del proyecto

La solución sigue una arquitectura en capas (**Clean Architecture** simplificada), dividida en 4 proyectos independientes conectados por referencias unidireccionales — una decisión deliberada para que la UI (WPF) sea reemplazable sin tocar la lógica de aplicación, y para poder testear `Application` sin levantar ninguna ventana.

```
TaskManagement.Desktop.slnx
└── src/
    ├── TaskManagement.Desktop.Contracts       (DTOs / contratos de la API — sin dependencias)
    ├── TaskManagement.Desktop.Application     (abstracciones, casos de uso, estado de sesión)
    ├── TaskManagement.Desktop.Infrastructure   (implementación: HTTP clients, seguridad/DPAPI)
    └── TaskManagement.Desktop                 (WPF: Views, ViewModels, arranque de la app)
```

| Proyecto | Responsabilidad | Depende de |
|---|---|---|
| **Contracts** | DTOs/records planos que representan los payloads de la API (requests/results) y enums de dominio (`TaskItemStatus`, `ProjectType`, `InvitationStatus`). | — |
| **Application** | Interfaces (`IAuthApiClient`, `ITasksApiClient`, `INavigationService`, `ITokenStorage`, etc.) y lógica de aplicación agnóstica de infraestructura, como `SessionManager` (estado de sesión reactivo). | Contracts |
| **Infrastructure** | Implementaciones concretas: clientes HTTP tipados para cada recurso de la API, el `AuthHeaderHandler` (inyecta el Bearer token y refresca en 401), y `DpapiTokenStorage` (persistencia cifrada de la sesión con Windows DPAPI). | Application |
| **Desktop (WPF)** | UI: `Views` (XAML) + `ViewModels` (MVVM con CommunityToolkit.Mvvm), navegación, temas claro/oscuro, converters, arranque vía `App.xaml.cs` con `Microsoft.Extensions.Hosting`. | Application, Infrastructure |

### Decisiones de diseño destacadas

- **MVVM real** con [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/) — `[ObservableProperty]` y `[RelayCommand]` eliminan el boilerplate manual de `INotifyPropertyChanged` y `ICommand`, manteniendo las Views sin lógica.
- **Inyección de dependencias de extremo a extremo** vía `Microsoft.Extensions.Hosting` (`Host.CreateDefaultBuilder`), configurada en `App.xaml.cs` con `AddApplication()` / `AddInfrastructure()` por capa — el mismo patrón que se usaría en un backend ASP.NET Core, aplicado a un cliente de escritorio.
- **Navegación basada en convención**: `NavigationService.NavigateTo<TViewModel>()` resuelve automáticamente la `View` correspondiente reemplazando `ViewModels` → `Views` y `ViewModel` → `View` en el namespace/nombre del tipo, y la inyecta en un `Frame` (`MainWindow.xaml`) — sin registrar cada par View/ViewModel a mano.
- **Sesión centralizada y reactiva**: `SessionManager` (singleton, `ObservableObject`) mantiene el usuario autenticado en memoria y notifica cambios (`IsAuthenticated`, `Username`) a toda la UI sin acoplar los ViewModels entre sí.
- **Logging estructurado** con Serilog (`Serilog.Extensions.Hosting`), configurado desde `appsettings.json`, con salida a archivo con rotación diaria.
- **Temas claro/oscuro** intercambiables en caliente vía `ThemeService`, que reemplaza el `ResourceDictionary` de colores activo sin reiniciar la app.

### Comunidades del código (según el knowledge graph del proyecto)

| Módulo | Nodos |
|---|---|
| ViewModels | 52 |
| Infrastructure/Api | 47 |
| Application/Abstractions | 41 |
| Converters | 27 |
| Views | 20 |
| Contracts/Projects | 12 |
| Contracts/Tasks | 11 |
| Services | 9 |

---

## Funcionalidades desarrolladas

### Autenticación y sesión
- Login con email/contraseña (`LoginViewModel`).
- Persistencia de sesión **cifrada localmente** con DPAPI (`%LocalAppData%\TaskManagementDesktop\session.dat`), restaurada automáticamente al iniciar la app — el usuario no vuelve a loguearse en cada apertura.
- Refresh automático de token: si una petición responde `401`, el `AuthHeaderHandler` refresca el token y reintenta la petición de forma transparente, sin que el usuario note un corte de sesión.
- Cierre de sesión con revocación del refresh token en el backend (best-effort).

### Proyectos
- Listado de proyectos del usuario (`ProjectsListViewModel`).
- Creación, edición y eliminación de proyectos (`ProjectFormViewModel`).
- Tipos de proyecto: **Personal** y **Compartido**.
- Vista de detalle de proyecto (`ProjectDetailViewModel`) con listado de tareas e invitación de miembros por email.

![Detalle de proyecto con tareas e invitaciones](docs/screenshots/detalle-proyecto.png)

### Colaboración / Invitaciones
- Invitar usuarios a un proyecto compartido, con autocompletado de sugerencias (`InviteSuggestions`).
- Bandeja de invitaciones recibidas, con acciones de **aceptar** / **rechazar** (`InvitationsViewModel`).
- Estados de invitación: Pendiente, Aceptada, Rechazada.

### Tareas
- Creación y edición de tareas dentro de un proyecto (`TaskFormViewModel`).
- Estados de tarea: **Pendiente**, **En Progreso**, **Completado**.
- Eliminación de tareas.
- **Adjuntos**: subir, listar, descargar y eliminar archivos adjuntos a una tarea.

### Notificaciones
- Listado paginado (cursor-based) de notificaciones (`NotificationsViewModel`, con `LoadMoreAsync`).
- Marcar notificación como leída al abrirla.

### UI / UX
- Ventana sin bordes nativos (`WindowChrome` custom) con controles propios de minimizar/maximizar/cerrar.
- Tema claro/oscuro intercambiable en tiempo real.
- Sidebar de navegación (Proyectos, Invitaciones, Notificaciones) visible solo con sesión activa.

> **Nota de transparencia:** el proyecto de Infraestructura referencia `Microsoft.AspNetCore.SignalR.Client`, pero actualmente no hay código que abra una conexión de Hub — es una dependencia instalada, no una funcionalidad activa (candidata para notificaciones en tiempo real a futuro).

---

## Conexión con el backend

La app consume una **API REST** externa (no incluida en este repositorio). La URL base se configura en `src/TaskManagement.Desktop/appsettings.json`:

```json
{
  "ApiBaseUrl": "http://localhost:5023"
}
```

### Cómo se conecta

- Cada recurso tiene su propio `HttpClient` tipado, registrado en `TaskManagement.Desktop.Infrastructure/DependencyInjection.cs` vía `services.AddHttpClient<TInterface, TImplementation>()`, todos apuntando a `ApiBaseUrl`.
- Todos los clientes (excepto `AuthApiClient`) usan el `DelegatingHandler` `AuthHeaderHandler`, que:
  1. Agrega el header `Authorization: Bearer <accessToken>` en cada request.
  2. Si la respuesta es `401 Unauthorized`, intenta refrescar el token vía `SessionManager.RefreshAsync()` y reintenta la petición original una sola vez.
- Los errores de la API se traducen a `ApiException`, parseando el `title` de un cuerpo tipo `ProblemDetails` cuando está disponible (`ApiResponseHandling`).
- La (de)serialización usa `System.Text.Json` en modo *web* con enums serializados como string (`JsonStringEnumConverter`).

### Clientes API disponibles (`TaskManagement.Desktop.Infrastructure/Api`)

| Cliente | Recurso |
|---|---|
| `AuthApiClient` | Login, refresh de token, logout |
| `ProjectsApiClient` | CRUD de proyectos |
| `TasksApiClient` | CRUD de tareas |
| `InvitationsApiClient` | Crear/responder invitaciones |
| `NotificationsApiClient` | Listado paginado y marcado de notificaciones como leídas |
| `AttachmentsApiClient` | Subida, descarga y borrado de adjuntos de tareas |
| `UsersApiClient` | Búsqueda de usuarios (sugerencias de invitación) |

### Endpoints de ejemplo (inferidos del código)

```
POST   /api/Auth/login
POST   /api/Auth/refresh
POST   /api/Auth/logout
GET    /api/Notifications?nextCursorId={id}
PATCH  /api/Notifications/{id}/read
```

> Para levantar el backend localmente, consulta el repositorio de la API correspondiente. Esta app **no funciona de forma standalone**: requiere que `ApiBaseUrl` apunte a una instancia accesible del backend.
