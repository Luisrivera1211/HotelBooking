# HotelBooking: Sistema de Gestión de Reservas de Hoteles (SGRH)

Rama de refactorización: de tres capas a **Clean Architecture orientada al dominio** (.NET 8, EF Core, SQL Server).

## Por qué este cambio

En la versión de tres capas, `Business` dependía de `Data`: las entidades eran clases de EF Core, los casos de uso importaban repositorios y resultados de la capa de datos, y las reglas de una reserva estaban repartidas entre el servicio y el repositorio. Por eso las reglas no se podían probar sin base de datos y cambiar la forma de guardar datos obligaba a tocar el negocio.

Ahora **todas las dependencias apuntan hacia adentro**, hacia el dominio.

```mermaid
flowchart TD
    Web[HotelBooking.Web] --> Application
    API[HotelBooking.API] --> Application
    Web -.solo registro de servicios.-> Infrastructure
    API -.solo registro de servicios.-> Infrastructure
    Infrastructure["Infrastructure<br/>EF Core, repositorios, SMTP, reloj"] --> Application
    Infrastructure --> Domain
    Application["Application<br/>casos de uso, puertos, DTOs"] --> Domain
    Domain["Domain<br/>entidades, objetos de valor, reglas<br/>(sin referencias)"]
```

## Estructura

| Proyecto | Contenido | Referencia a |
|---|---|---|
| `HotelBooking.Domain` | Entidades con comportamiento (`Reservation`), objetos de valor (`StayPeriod`), política de reserva (`BookingPolicy`), enums, `Result` | Ninguna |
| `HotelBooking.Application` | Casos de uso, puertos (repositorios, `IClock`, `IEmailSender`, `ICurrentUser`), DTOs, mappers, `OperationResult` | Domain |
| `HotelBooking.Infrastructure` | `DbContext`, repositorios de EF Core, `SmtpEmailSender`, `SystemClock` | Application, Domain |
| `HotelBooking.Web` | Aplicación MVC | Application, Infrastructure |
| `HotelBooking.API` | API REST con Swagger | Application, Infrastructure |
| `tests/HotelBooking.Domain.Tests` | Reglas de negocio con objetos en memoria | Domain |
| `tests/HotelBooking.Application.Tests` | Casos de uso con repositorios en memoria y pruebas de arquitectura | Application, Domain |
| `tests/HotelBooking.Infrastructure.Tests` | Compatibilidad del modelo con el esquema | Infrastructure |

Web y API solo referencian `Infrastructure` para registrar los servicios en `Program.cs`
(`AddApplication()` y `AddInfrastructure()`).

### De dónde viene cada pieza

- `Business` → `Application`.
- `Data` se repartió: entidades y enums → `Domain`; interfaces de repositorio y resultados → `Application`; `DbContext` y repositorios → `Infrastructure`.

### Dónde viven las reglas de reserva

| Regla | Dónde |
|---|---|
| Salida posterior a la entrada, entrada no pasada | `StayPeriod.Create` |
| Habitación disponible, piso activo, capacidad, sin solapamiento, total | `BookingPolicy.Evaluate` |
| Transiciones de estado (confirmar, cancelar, modificar) | `Reservation.Confirm / Cancel / Reschedule` |
| La fecha de hoy | Puerto `IClock` |

## Compilar y probar

```bash
dotnet restore HotelBooking.sln
dotnet build HotelBooking.sln -c Release
dotnet test  HotelBooking.sln -c Release
```

Resultado actual: **35 pruebas, todas correctas** (23 Domain, 10 Application, 2 Infrastructure).
Las pruebas de `Domain` y `Application` no usan base de datos.

## Ejecutar

1. Configura `ConnectionStrings:DefaultConnection` en el `appsettings.json` de `HotelBooking.Web`
   (la misma base de datos de siempre; **el esquema no cambió**, no hay migraciones).
2. Configura el correo en la sección `Email` de ese mismo archivo:

   ```json
   "Email": {
     "Host": "smtp.gmail.com",
     "Port": 587,
     "EnableSsl": true,
     "User": "tu-correo@gmail.com",
     "From": "tu-correo@gmail.com",
     "FromName": "Nombre del hotel"
   }
   ```

3. Guarda la contraseña como secreto, nunca en el repositorio:

   ```bash
   cd HotelBooking.Web
   dotnet user-secrets init
   dotnet user-secrets set "Email:Password" "tu-contraseña-de-aplicación"
   ```

4. Ejecuta `HotelBooking.Web` (o `HotelBooking.API` para Swagger).

## Documentación

Diagnóstico, alternativas consideradas y justificación: ver el documento de diagnóstico y propuesta de la práctica.

## Pendiente

- Los módulos de hoteles, bloques, pisos, huéspedes y empleados se movieron a las capas nuevas, pero sus reglas siguen en los servicios.
- `EmployeeService` recibe `IConfiguration` y `PasswordHasher` vive en `Application`; deberían pasar a puertos.
- Quedan advertencias de nulabilidad y de `using` repetidos que no impiden compilar.
- `Web` y `API` no tienen pruebas automatizadas.
