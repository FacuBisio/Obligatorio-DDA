# Complejo Deportivo Salto Norte — API REST

API REST desarrollada en **C\# / .NET 8 (LTS)** bajo **Arquitectura Onion** para la gestión integral de espacios deportivos, socios, reservas, tarifas dinámicas, notificaciones e informes de ocupación del **Complejo Deportivo Salto Norte**.

- **Carrera:** Analista Programador — Tecnológico CTC Salto  
- **Asignatura:** Diseño y Desarrollo de Aplicaciones (Obligatorio 2026\)  
- **Integrantes:** Gustavo Núñez y Facundo Bisio  
- **Rama a evaluar:** `main`  
- **URL Pública (Azure App Service):** `https://complejo-deportivo-api-nunezbisio-cwadb3chajc7frhr.chilecentral-01.azurewebsites.net`  
- **Endpoint de Salud:** `https://complejo-deportivo-api-nunezbisio-cwadb3chajc7frhr.chilecentral-01.azurewebsites.net/health`

---

## 1\. Arquitectura de la Solución

La solución (`ObligatorioDDA.ComplejoDeportivo.sln`) está organizada en 6 proyectos con flujo de dependencias estrictamente dirigido hacia el núcleo del negocio:

```
ComplejoDeportivo.Domain          --> Núcleo puro (Entidades, Enums, Excepciones, Estrategias, Interfaces de Repositorio)
ComplejoDeportivo.DomainServices  --> Servicios de dominio (CalculadoraPrecioReserva) -> depende solo de Domain
ComplejoDeportivo.Application     --> Casos de uso, DTOs, UnitOfWork, Observer de avisos, Template Method de informes -> depende de Domain y DomainServices
ComplejoDeportivo.Infrastructure  --> EF Core, SQL Server, Migraciones, DbInitializer, JWT, Hash, Notificadores -> depende de Application y Domain
ComplejoDeportivo.WebApi          --> Controladores REST, Auth/Authz JWT, Middleware ProblemDetails -> depende de Application, Infrastructure, DomainServices y Domain
ComplejoDeportivo.Tests           --> Pruebas automatizadas con xUnit, Moq y EF Core InMemory
```

### Patrones de Diseño Aplicados

- **Composite (jerarquía recursiva):** `Espacio` soporta divisiones multinivel (`EspacioPadre` / `SubEspacios`), propagando bloqueos por fuera de servicio y solapamientos de reservas entre ancestros y descendientes.  
- **Strategy \+ Pipeline:**  
  - `CategoriaSocio` (`SocioRegular`, `SocioPremium`) con `FabricaCategoriaSocio` para descuentos por categoría extensibles.  
  - `IReglaPrecio` (`ReglaAltaDemanda`, `ReglaDescuentoCategoria`, `PromoMartesAJuevesTarde`, `PromoMasDeUnaFranja`) encadenadas en `CalculadoraPrecioReserva`.  
- **Observer:** `PublicadorEventosReserva` e `IObservadorReserva` (`NotificadorLog`, `NotificadorEmailSimulado`, `NotificadorWhatsAppSimulado`) con aislamiento de excepciones por canal para que un fallo de envío nunca deshaga una reserva confirmada.  
- **Template Method:** `GeneradorInformeOcupacion` define el algoritmo invariante de recolección, filtrado, agrupación y totalización, delegando el formato a `InformeOcupacionTabla` e `InformeOcupacionCsv`.  
- **Repository & Unit of Work:** `IUnitOfWork` coordina los repositorios y garantiza atomicidad transaccional en `Commit()`.

---

## 2\. Requisitos Previos

- **.NET SDK 8.0** (o superior)  
- **SQL Server** / **SQL Server LocalDB** (para ejecución local)  
- **dotnet-ef** (opcional, para gestión manual de migraciones):

```sh
dotnet tool install --global dotnet-ef
```

- **ReportGenerator** (opcional, para generar reporte HTML de cobertura):

```sh
dotnet tool install --global dotnet-reportgenerator-globaltool
```

---

## 3\. Cómo Ejecutar Localmente

1. **Clonar el repositorio:**

```sh
git clone <URL_DEL_REPOSITORIO>
cd <NOMBRE_CARPETA_REPO>
```

2. **Configurar secretos fuera del repositorio (`User Secrets`):** El proyecto no almacena claves JWT ni cadenas de conexión de producción en el código fuente. Para ejecutar localmente, inicializar `user-secrets` en `ComplejoDeportivo.WebApi`:

```sh
cd ComplejoDeportivo.WebApi
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:sqlserver" "Server=(localdb)\\mssqllocaldb;Database=ComplejoDeportivoDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "Jwt:Key" "ClaveSuperSecretaDeDesarrolloParaJwtDeAlMenos32Caracteres!"
```

3. **Compilar y ejecutar la API:**

```sh
dotnet run --project ComplejoDeportivo.WebApi
```

   Al iniciar, `DbInitializer.SeedAsync` ejecuta automáticamente `Database.MigrateAsync()` y carga los datos iniciales de prueba.

   - **Swagger UI (solo entorno `Development`):** `https://localhost:<puerto>/swagger`  
   - **Health Check:** `https://localhost:<puerto>/health`

---

## 4\. Usuarios y Datos de Prueba (Seed)

Al arrancar por primera vez contra una base vacía, el sistema crea automáticamente:

### Credenciales de Acceso (JWT)

| Rol | Email | Contraseña | Socio Asociado |
| :---- | :---- | :---- | :---- |
| **Administrador** | `admin@complejo.com` | `Admin123!` | `null` (acceso total) |
| **Socio** | `maria.gomez@club.com` | `Socio123!` | `Id = 2` (María Gómez — Premium) |

### Datos Iniciales Cargados

- **Espacios:**  
  1. `Cancha Fútbol 11 Principal` (Capacidad: 22, Base: \$2400/h) — **Espacio divisible** (`EsDividido = true`, sub-espacios IDs `5` y `6`).  
  2. `Cancha Tenis Polvo de Ladrillo` (Capacidad: 4, Base: \$900/h) — Activo.  
  3. `Cancha Pádel Cristal` (Capacidad: 4, Base: \$1100/h) — Activo.  
  4. `Cancha Básquetbol Techada` (Capacidad: 10, Base: \$1500/h) — **Fuera de servicio** (`FueraDeServicio = true`).  
  5. `Cancha Fútbol 5 Norte` (Capacidad: 10, Base: \$1400/h) — Sub-espacio de ID `1`.  
  6. `Cancha Fútbol 5 Sur` (Capacidad: 10, Base: \$1400/h) — Sub-espacio de ID `1`.  
- **Socios:**  
  1. `Juan Pérez` (`juan.perez@club.com`) — Categoría `Regular`, al día.  
  2. `María Gómez` (`maria.gomez@club.com`) — Categoría `Premium`, al día.  
  3. `Carlos Rodríguez` (`carlos.rodriguez@club.com`) — Categoría `Regular`, **Moroso** (`EsMoroso = true`).  
- **Reservas:** 4 reservas precargadas en estados `PendientePago`, `Confirmada`, `Cancelada` y `Finalizada`.

---

## 5\. Cómo Ejecutar las Pruebas y Generar Cobertura

Desde la raíz de la solución:

1. **Ejecutar toda la suite de pruebas (`xUnit`):**

```sh
dotnet test
```

2. **Ejecutar pruebas recolectando cobertura de código (`Coverlet`):**

```sh
dotnet test --collect:"XPlat Code Coverage" --results-directory ./TestResults
```

3. **Generar reporte visual HTML de cobertura:**

```sh
reportgenerator -reports:"./TestResults/**/coverage.cobertura.xml" -targetdir:"./coveragereport" -reporttypes:Html
```

   Abrir `./coveragereport/index.html` en cualquier navegador para inspeccionar el detalle por ensamblado y clase.

---

## 6\. Principales Endpoints de la API

Todos los endpoints (excepto `/health` y `POST /api/Auth/login`) requieren cabecera `Authorization: Bearer <token>`.

| Recurso | Método y Ruta | Roles Permitidos | Descripción |
| :---- | :---- | :---- | :---- |
| **Salud** | `GET /health` | Público | Verifica estado operativo de la API (`200 OK`). |
| **Auth** | `POST /api/Auth/login` | Público | Autentica credenciales y devuelve token JWT. |
| **Auth** | `POST /api/Auth/registrar` | `Administrador` | Registra un nuevo usuario (`Administrador` o `Socio`). |
| **Espacios** | `GET /api/Espacios` | Autenticado | Lista espacios paginados con filtro opcional (`nombre`, `fueraDeServicio`). |
| **Espacios** | `GET /api/Espacios/{id}/disponibilidad?fecha=YYYY-MM-DD` | Autenticado | Consulta disponibilidad horaria (08:00 a 23:00) considerando jerarquía. |
| **Espacios** | `POST /api/Espacios` | `Administrador` | Crea un espacio simple o sub-espacio asociado a un padre. |
| **Espacios** | `PATCH /api/Espacios/{id}/estado-servicio?fueraDeServicio=bool` | `Administrador` | Pone fuera de servicio o habilita un espacio. |
| **Socios** | `GET /api/Socios` | `Administrador` | Lista socios paginados. |
| **Socios** | `GET /api/Socios/{id}` | `Administrador` / Dueño | Consulta ficha de un socio (control de acceso por recurso). |
| **Socios** | `POST /api/Socios` | `Administrador` | Registra un nuevo socio. |
| **Socios** | `PATCH /api/Socios/{id}/moroso?esMoroso=bool` | `Administrador` | Marca o libera a un socio como moroso. |
| **Socios** | `PATCH /api/Socios/{id}/categoria?categoria=...` | `Administrador` | Cambia la categoría del socio (`Regular`, `Premium`). |
| **Reservas** | `POST /api/Reservas` | `Administrador` / Dueño | Crea una reserva (`PendientePago`), calcula tarifa y notifica. |
| **Reservas** | `GET /api/Reservas/{id}` | `Administrador` / Dueño | Consulta el detalle de una reserva. |
| **Reservas** | `GET /api/Reservas/socio/{socioId}` | `Administrador` / Dueño | Lista paginada de reservas de un socio. |
| **Reservas** | `PATCH /api/Reservas/{id}/confirmar-pago` | `Administrador` | Confirma el pago dentro de los 30 minutos de gracia. |
| **Reservas** | `PATCH /api/Reservas/{id}/cancelar` | `Administrador` / Dueño | Cancela reserva y calcula reintegro (100% \>= 24h, configurable \< 24h). |
| **Reservas** | `PATCH /api/Reservas/{id}/finalizar` | `Administrador` | Marca como finalizada una reserva confirmada cuyo horario ya pasó. |
| **Informes** | `GET /api/Informes/ocupacion?desde=...&hasta=...&formato=tabla|csv` | `Administrador` | Genera informe de ocupación y recaudación en formato tabla o CSV. |

### Manejo de Errores (`ProblemDetails` RFC 7807\)

- `400 Bad Request`: Errores de formato o validación de esquema en el payload.  
- `401 Unauthorized` / `403 Forbidden`: Token ausente/inválido o intento de acceder a recursos de otro socio.  
- `404 Not Found`: Entidad solicitada inexistente (`ExcepcionEntidadNoEncontrada`).  
- `409 Conflict`: Conflicto de concurrencia optimista (`DbUpdateConcurrencyException`).  
- `422 Unprocessable Entity`: Violación de regla de negocio (`ExcepcionDeDominio`).

---

## 7\. Despliegue en Microsoft Azure

La aplicación se encuentra desplegada en **Azure App Service (Linux)** conectada a una base de datos **Azure SQL Database** (`ComplejoDeportivoDb`):

1. **Variables de entorno en Azure Portal (`Configuración -> Variables de entorno`):**  
   - `ConnectionStrings__sqlserver`: Cadena de conexión ADO.NET hacia el servidor Azure SQL con autenticación SQL.  
   - `Jwt__Key`: Clave simétrica secreta de producción (\>= 32 caracteres).  
   - `Jwt__Issuer`: `ComplejoDeportivoApi`  
   - `Jwt__Audience`: `ComplejoDeportivoClientes`  
   - `ASPNETCORE_ENVIRONMENT`: `Production` (desactiva Swagger UI en producción).  
2. **Publicación desde Visual Studio:**  
   - Perfil de publicación Web Deploy / ZIP Deploy hacia el App Service `complejo-deportivo-api-nunezbisio` en modo autocontenido (`linux-x64`).  
   - Al arrancar la instancia en Azure, `DbInitializer.SeedAsync` aplica automáticamente las migraciones de EF Core sobre Azure SQL y siembra los datos iniciales si la base está vacía.