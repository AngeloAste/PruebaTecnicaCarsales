# Buenas Prácticas Aplicadas en el Proyecto

Este documento describe todas las buenas prácticas de desarrollo aplicadas en este proyecto.

## 1. Principios SOLID

### Single Responsibility Principle (SRP)
- Cada clase tiene una única responsabilidad bien definida.
- `RickAndMortyClient`: consumo de la API externa (HTTP, URLs y deserialización).
- `EpisodesService`: orquestación de llamadas, reglas del BFF, paginación/filtros y mapping.
- `GlobalExceptionMiddleware`: manejo centralizado de errores y respuestas consistentes.

### Open/Closed Principle (OCP)
- El sistema es extensible sin modificar código existente.
- `IRickAndMortyClient` y `IEpisodesService` permiten múltiples implementaciones (por ejemplo, mocks para testing).

### Liskov Substitution Principle (LSP)
- Las implementaciones pueden sustituir a sus interfaces sin romper el sistema.
- Cualquier implementación de `IRickAndMortyClient` o `IEpisodesService` puede ser inyectada.

### Interface Segregation Principle (ISP)
- Interfaces pequeñas y específicas.
- `IEpisodesService` expone solo operaciones relacionadas con episodios.
- `IRickAndMortyClient` encapsula exclusivamente operaciones externas necesarias para el BFF.

### Dependency Inversion Principle (DIP)
- Las dependencias se manejan por abstracciones.
- Los controllers dependen de `IEpisodesService`, no de implementaciones concretas.

---

## 2. Patrones de Diseño

### Options Pattern
**Archivos:** `Contracts/Common/RickAndMortyOptions.cs`
- Configuración fuertemente tipada desde `appsettings.json`.
- Type-safety e IntelliSense.
- Facilita validación y mantenimiento de configuración (BaseUrl, TimeoutSeconds, RetryCount, etc.).

### DTO / Contracts Pattern (Data Transfer Object)
**Archivos:** `Contracts/Dtos/EpisodeDto.cs`, `Contracts/Dtos/EpisodeListResponseDto.cs`
- Control sobre qué datos exponemos al frontend.
- Contrato estable del BFF, desacoplado del proveedor externo.
- Optimización (por ejemplo, `CharacterCount` vs lista completa si no se requiere).

### Mapper Pattern
**Archivos:** `Services/EpisodesService.cs`
- El mapping de modelos externos a DTOs del frontend se realiza de forma inline dentro del service para mantener el BFF compacto.
- Centraliza la lógica de conversión en un único punto, evitando duplicación de código (DRY).
- Garantiza un contrato de salida consistente hacia el frontend, desacoplándolo de la estructura del proveedor externo.

### Client/Service Pattern
**Archivos:** `Clients/IRickAndMortyClient.cs`, `Clients/RickAndMortyClient.cs`, `Services/IEpisodesService.cs`, `Services/EpisodesService.cs`
- **Clients** encapsula el acceso externo (HTTP, rutas, deserialización, manejo de status del proveedor).
- **Services** implementa la lógica del BFF: validación temprana, orquestación de llamadas al client, aplicación de reglas de presentación (paginación y filtros) y mapping de modelos externos a DTOs expuestos al frontend.
- Esta separación facilita el testing mediante mocks, mantiene los controllers delgados y desacopla al frontend de cambios en la API externa.

### Middleware Pattern
**Archivos:** `Common/GlobalExceptionMiddleware.cs`
- Manejo centralizado de errores (excepciones no controladas y errores del BFF).
- Respuesta consistente (`ErrorResponse`) para todos los endpoints.
- Logging centralizado y mapeo de códigos HTTP (ej. 502 ante fallos del proveedor externo).
- Cross-cutting concerns: evita duplicación de try/catch en controllers.

---

## 3. Resilience Patterns (Polly) — preparado
**Archivo:** `Program.cs`

### Retry Policy
- Reintentos automáticos ante fallos transitorios.
- Backoff exponencial.
- Evita fallos intermitentes en el consumo del proveedor externo.

### Circuit Breaker
- Detiene peticiones si hay muchos fallos consecutivos.
- Permite recuperación del servicio externo.
- Evita cascada de fallos.

---

## 4. Manejo de Errores

### Custom Exceptions
**Archivos:** `Common/ApiException.cs`, `Common/ExternalApiException.cs`
- Excepciones específicas del BFF.
- Incluyen contexto adicional (por ejemplo, `StatusCode` del proveedor).
- Facilitan debugging y respuestas HTTP correctas.

### Global Error Handler
**Archivos:** `Common/GlobalExceptionMiddleware.cs`
- Captura excepciones no manejadas.
- Entrega respuestas de error consistentes.
- Centraliza logging de errores.

### Structured Logging
- Uso de placeholders `{Parameter}`.
- Niveles correctos (`Information`, `Warning`, `Error`).
- Información contextual para diagnóstico.

---

## 5. Validación y Seguridad

### Data Annotations
**Archivos:** `Controllers/EpisodesController.cs`
- Validación automática de parámetros.
- `[Range]`, `[MaxLength]`, etc.
- Reduce boilerplate y se apoya en `[ApiController]`.

### Guard Clauses
**Archivos:** Servicios y clients
- Validación temprana de dependencias (null checks en constructores).
- Fail-fast cuando un parámetro no es válido.

### CORS Configuration
**Archivos:** `Program.cs`, `appsettings.json`
- Configuración de orígenes permitidos.
- Seguridad cross-origin para el frontend local.

---

## 6. Documentación

### XML Comments
- Métodos y controllers documentados.
- Mejora IntelliSense.
- Swagger genera documentación automática.

### OpenAPI/Swagger
**Archivo:** `Program.cs`
- Documentación interactiva de la API.
- Especificación de respuestas (200, 400, 404, 502).
- Facilita pruebas e integración.

### README y Documentación
- Instrucciones claras de setup.
- Arquitectura del proyecto.
- Este archivo de buenas prácticas.


## 7. Arquitectura y Organización

### Separación por Capas
```
├── Clients/ → Acceso a APIs externas (HttpClient)
├── Services/ → Lógica del BFF (orquestación, reglas, paginación, mapping)
├── Controllers/ → Endpoints HTTP (delgados)
├── Contracts/ → Contratos de datos (DTOs frontend + modelos externos + Options)
├── Common/ → Cross-cutting (errores, excepciones, middleware, extensiones DI)
├── Program.cs
└── appsettings.json
```

### Dependency Injection
- Todas las dependencias inyectadas
- Facilita testing
- Loose coupling

### Health Checks
**Archivo:** `Program.cs`
- Endpoint `/health` para monitoreo
- Verificación de dependencias externas
- Integración con orquestadores

## 8. Código Limpio (Clean Code)

### Eliminación de Magic Strings / Numbers
- Uso de constantes centralizadas cuando aplica.
- Código más legible y mantenible.

### Métodos Pequeños y Cohesivos
- Cada método hace una cosa
- Nombres descriptivos
- Máximo 20-30 líneas por método

### Código Auto-Documentado
 

## 9. Testing (Preparado para)

### Testability
- Inyección de dependencias facilita mocking
- Interfaces permiten crear test doubles
- Métodos pequeños facilitan unit testing
- Validación separada en métodos privados

### Separation of Concerns
- Lógica de negocio separada de infraestructura
- Fácil testear servicios sin llamar APIs reales
- Mappers puros (sin efectos secundarios)

## 10. Performance y Optimización

### HttpClient Factory
**Archivo:** `Program.cs`
- Previene socket exhaustion
- Reutilización de conexiones
- Pool de HttpClients

### Async/Await Consistency
- Todas las operaciones I/O son asíncronas.
- Mejor escalabilidad y uso de recursos.

### DTOs Optimizados
- Solo se envía la información necesaria al frontend.
- Menor payload y mejor performance de red.

## Resumen

Este proyecto demuestra conocimientos avanzados de:
- ✅ Arquitectura BFF clara y mantenible  
- ✅ Principios SOLID aplicados consistentemente  
- ✅ Patrones de diseño adecuados al contexto  
- ✅ Manejo de errores robusto y centralizado  
- ✅ Código desacoplado y testeable  
- ✅ Preparado para resiliencia y escalabilidad  
- ✅ Documentación completa y profesional 
