# Buenas Prácticas Aplicadas en el Proyecto

Este documento describe todas las buenas prácticas de desarrollo aplicadas en este proyecto.

## 1. Principios SOLID

### Single Responsibility Principle (SRP)
- Cada clase tiene una única responsabilidad bien definida
- `RickAndMortyService`: Solo consumir la API externa
- `EpisodeMapper`: Solo convertir entre modelos
- `ErrorHandlingMiddleware`: Solo manejar errores

### Open/Closed Principle (OCP)
- Interfaces permiten extender funcionalidad sin modificar código existente
- `IRickAndMortyService` permite múltiples implementaciones

### Liskov Substitution Principle (LSP)
- Implementaciones pueden sustituir interfaces sin romper el sistema
- Cualquier `IRickAndMortyService` puede ser inyectado

### Interface Segregation Principle (ISP)
- Interfaces específicas y pequeñas
- `IRickAndMortyService` solo expone métodos necesarios

### Dependency Inversion Principle (DIP)
- Dependencias por abstracción, no por implementación concreta
- Controllers dependen de `IRickAndMortyService`, no de `RickAndMortyService`

## 2. Patrones de Diseño

### Options Pattern
**Archivos:** `Configuration/RickAndMortyApiOptions.cs`, `Configuration/CorsOptions.cs`
- Configuración fuertemente tipada desde `appsettings.json`
- Type-safety y IntelliSense
- Facilita validación de configuración

### DTO Pattern (Data Transfer Object)
**Archivos:** `DTOs/EpisodeDto.cs`, `DTOs/PagedResponseDto.cs`
- Separa modelo interno de API externa
- Control sobre qué datos exponemos
- Optimización (CharacterCount vs lista completa)

### Mapper Pattern
**Archivos:** `Mappers/EpisodeMapper.cs`
- Centraliza lógica de conversión
- Extension methods para API fluida
- Código DRY (Don't Repeat Yourself)

### Repository/Service Pattern
**Archivos:** `Services/IRickAndMortyService.cs`, `Services/RickAndMortyService.cs`
- Abstrae acceso a datos externos
- Facilita testing con mocks
- Separación de responsabilidades

### Middleware Pattern
**Archivos:** `Middleware/ErrorHandlingMiddleware.cs`
- Manejo centralizado de errores
- Cross-cutting concerns

## 3. Resilience Patterns (Polly)

**Archivo:** `Program.cs`

### Retry Policy
- Reintentos automáticos en caso de fallo
- Backoff exponencial (2^n segundos)
- Previene sobrecarga del servidor

### Circuit Breaker
- Detiene peticiones si hay muchos fallos consecutivos
- Permite recuperación del servicio externo
- Evita cascada de fallos

## 4. Manejo de Errores

### Custom Exceptions
**Archivos:** `Exceptions/RickAndMortyApiException.cs`
- Excepciones específicas del dominio
- Incluyen contexto adicional (StatusCode)
- Facilitan debugging

### Global Error Handler
**Archivos:** `Middleware/ErrorHandlingMiddleware.cs`
- Captura todas las excepciones no manejadas
- Respuestas de error consistentes
- Logging centralizado

### Structured Logging
- Uso de placeholders `{Parameter}` en lugar de concatenación
- LogInformation, LogWarning, LogError según severidad
- Información contextual en cada log

## 5. Validación y Seguridad

### Data Annotations
**Archivos:** `Controllers/EpisodesController.cs`
- Validación automática de parámetros
- `[Range]`, `[MaxLength]`, etc.
- Reduce código boilerplate

### Guard Clauses
**Archivos:** Todos los servicios y controladores
- Null checks en constructores
- Validación de parámetros temprana
- Fail-fast pattern

### CORS Configuration
**Archivos:** `Program.cs`, `Configuration/CorsOptions.cs`
- Configuración centralizada de orígenes permitidos
- Seguridad cross-origin

## 6. Documentación

### XML Comments
- Todos los métodos públicos documentados
- IntelliSense en IDEs
- Swagger genera documentación automática

### OpenAPI/Swagger
**Archivo:** `Program.cs`
- Documentación interactiva de la API
- Especificación de tipos de respuesta
- Facilita integración con clientes

### README y Documentación
- Instrucciones claras de setup
- Arquitectura del proyecto
- Este archivo de buenas prácticas

## 7. Arquitectura y Organización

### Separación por Capas
```
Controllers/     → Capa de presentación (API)
Services/        → Lógica de negocio
DTOs/            → Contratos de datos
Models/          → Modelos de dominio
Mappers/         → Transformación de datos
Configuration/   → Configuración
Constants/       → Valores constantes
Exceptions/      → Excepciones personalizadas
Middleware/      → Cross-cutting concerns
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

### Eliminación de Magic Strings/Numbers
**Archivos:** `Constants/ApiConstants.cs`
- Todas las constantes centralizadas
- Fácil mantenimiento
- Type-safety

### Métodos Pequeños y Cohesivos
- Cada método hace una cosa
- Nombres descriptivos
- Máximo 20-30 líneas por método

### Código Auto-Documentado
- Nombres claros de variables y métodos
- Lógica fácil de seguir
- Comentarios solo cuando es necesario explicar el "por qué"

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
- Todos los métodos I/O son asíncronos
- Evita bloqueos de threads
- Mejor escalabilidad

### DTOs Optimizados
- Solo datos necesarios (CharacterCount vs lista completa)
- Reduce payload de respuestas
- Mejor performance en red

## Resumen

Este proyecto demuestra conocimientos avanzados de:
- ✅ Arquitectura limpia y mantenible
- ✅ Patrones de diseño profesionales
- ✅ Resiliencia y manejo de errores robusto
- ✅ Código testeable y desacoplado
- ✅ Documentación completa
- ✅ Seguridad y validación
- ✅ Performance optimizado
- ✅ Principios SOLID aplicados consistentemente
