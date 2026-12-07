# Registro de Uso de Inteligencia Artificial (`IA.md`)

En cumplimiento con las pautas establecidas en la sección *Aclaraciones* del Obligatorio 2026 (*Diseño y Desarrollo de Aplicaciones — Tecnológico CTC Salto*), se documenta el uso puntual realizado de herramientas de Inteligencia Artificial durante el desarrollo del proyecto **Complejo Deportivo Salto Norte**.

El diseño del modelo de dominio, la arquitectura en capas, la selección y justificación de patrones de diseño y la codificación de la lógica de negocio fueron realizados íntegramente por los integrantes del equipo. El uso de IA se limitó exclusivamente a:

1. Generación de borradores de casos de prueba automatizados con **xUnit** y **Moq**.  
2. Consultas puntuales de sintaxis de **Entity Framework Core**, configuración de **Swagger/JWT** y resolución de errores de despliegue en **Microsoft Azure** y **Postman**.

---

## Registro Detallado de Interacciones

### 1\. Generación de estructura base de pruebas unitarias para el Dominio (`EspacioTests` y `ReservaTests`)

- **Qué se pidió:** A partir de las clases de dominio ya implementadas (`Espacio` y `Reserva`), se solicitó generar casos de prueba unitarios en `xUnit` para verificar validaciones de invariantes, jerarquía de espacios divisibles, vencimiento de reservas a los 30 minutos y cálculo de reintegro ante cancelación.  
- **Qué se aceptó:** Se aceptó la estructura de `[Fact]` y `[Theory]` con `[InlineData]` para probar valores límite de duración (0 y 4 horas), nombres vacíos, capacidades negativas y transiciones de estado.  
- **Qué se corrigió y por qué:**  
  - En los tests de tiempo (`ConfirmarPago` y `Cancelar`), la IA inicialmente usó `DateTime.Now` relativo, lo que generaba resultados inconsistentes por la diferencia entre UTC y la zona horaria del negocio (`America/Montevideo`, UTC-3). Se corrigió fijando fechas explícitas en UTC (`DateTimeKind.Utc`, ej. `12:00 UTC = 09:00 local`) para asegurar determinismo total en cualquier máquina o servidor.  
  - En el test de superposición entre espacio padre (`Cancha Fútbol 11`) y sub-espacio (`Cancha Fútbol 7 A`), la IA intentaba agregar la reserva directamente a `IReadOnlyCollection<Reserva>`; se ajustó el test para poblar el campo privado `_reservas` simulando la hidratación que realiza EF Core desde el repositorio.

### 2\. Pruebas de capa de Aplicación con dobles (`ReservaServiceTests`)

- **Qué se pidió:** Se pidió un ejemplo de configuración de mocks con `Moq` para `IUnitOfWork`, `IRelojSistema` e `IObservadorReserva` con el fin de aislar `ReservaService` de la base de datos y del reloj del sistema.  
- **Qué se aceptó:** Se aceptó la configuración del constructor de `ReservaServiceTests` exponiendo los repositorios mockeados a través de `_uowMock.Setup(u => u.ReservaRepository)...` y la verificación de invocaciones con `.Verify(..., Times.Once)`.  
- **Qué se corrigió y por qué:**  
  - En el caso `ConfirmarPago_SiVencioElPlazo`, la IA verificaba únicamente que se lanzara `ExcepcionDeDominio`, pero omitía comprobar que el servicio persistiera el cambio de estado a `EstadoReserva.Vencida`. Se agregó `Assert.Equal(EstadoReserva.Vencida, reserva.Estado)` y `_uowMock.Verify(u => u.Commit(), Times.Once)` antes de relanzar la excepción, reflejando el comportamiento real requerido.

### 3\. Pruebas de acceso a datos con EF Core InMemory (`RepositoriosTests`)

- **Qué se pidió:** Se consultó cómo verificar en un test de repositorio (`EspacioRepository.ObtenerConJerarquiaYReservas`) que la consulta realmente carga la jerarquía padre-hijos y sus reservas desde la base de datos y no desde la caché de entidades rastreadas en memoria por el `DbContext`.  
- **Qué se aceptó:** Se aceptó el uso de `UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())` para aislar cada ejecución de test y el llamado a `context.ChangeTracker.Clear()` previo a la consulta de lectura.  
- **Qué se corrigió y por qué:**  
  - Se ajustó la creación de la reserva de prueba para pasar `ahoraUtc` anterior en 24 horas a la fecha del turno, evitando que la validación de anticipación mínima de 2 horas del constructor de `Reserva` fallara al ejecutar el test.

### 4\. Consultas puntuales de herramientas (EF Core, Swagger JWT y diagnóstico de despliegue en Azure/Postman)

- **Qué se pidió:**  
  1. Sintaxis de Fluent API en EF Core para configurar una propiedad sombra `RowVersion` (`IsRowVersion()`) y el acceso por campo privado (`UsePropertyAccessMode(PropertyAccessMode.Field)`) en la navegación `SubEspacios`.  
  2. Configuración de `AddSecurityDefinition` y `AddSecurityRequirement` en `Swashbuckle` (`AddSwaggerGen`) para habilitar la autenticación `Bearer JWT` en Swagger UI.  
  3. Diagnóstico de errores durante las pruebas de despliegue en Azure App Service y Azure SQL: error `ENOTFOUND` en Postman (causado por un carácter distinto en el hash aleatorio del subdominio asignado por Azure en la región `chilecentral-01` y un espacio en la variable `{{baseUrl}}`) y configuración de variables de entorno con doble guion bajo (`ConnectionStrings__sqlserver`, `Jwt__Key`).  
- **Qué se aceptó:** Se aceptaron las configuraciones de Fluent API en `EspacioConfiguration` y `ReservaConfiguration`, la definición de seguridad en `Program.cs` y la corrección de la URL base en Postman.  
- **Qué se corrigió y por qué:**  
  - Se restringió el middleware `app.UseSwagger()` y `app.UseSwaggerUI()` exclusivamente al entorno `app.Environment.IsDevelopment()` (en lugar de dejarlo habilitado en producción como sugería el ejemplo genérico), siguiendo las buenas prácticas de seguridad de APIs (OWASP API Top 10).

---

## Declaración de Autoría

Todos los casos de prueba incluidos en `ComplejoDeportivo.Tests` fueron revisados, depurados y ejecutados por los integrantes del equipo, quienes comprenden íntegramente su funcionamiento y están en condiciones de explicarlos y modificarlos durante la defensa oral.