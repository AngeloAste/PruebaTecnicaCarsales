# Prueba Técnica Carsales

Aplicación full-stack para consultar información de episodios de Rick and Morty utilizando arquitectura BFF (Backend for Frontend).

## Tabla de Contenidos

- [Descripción](#descripción)
- [Tecnologías Utilizadas](#tecnologías-utilizadas)
- [Arquitectura](#arquitectura)
- [Requisitos Previos](#requisitos-previos)
- [Instalación y Ejecución](#instalación-y-ejecución)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Características Implementadas](#características-implementadas)
- [Buenas Prácticas Aplicadas](#buenas-prácticas-aplicadas)
- [API Endpoints](#api-endpoints)
- [Capturas de Pantalla](#capturas-de-pantalla)

## Descripción

Esta aplicación permite explorar los episodios de la serie Rick and Morty mediante una interfaz web moderna y responsiva. Implementa una arquitectura BFF donde el frontend Angular se comunica con un backend .NET 8 que actúa como intermediario con la API pública de Rick and Morty.

## Tecnologías Utilizadas

### Backend
- **.NET 8** - Framework web de Microsoft
- **ASP.NET Core Web API** - Para crear la API REST
- **Polly** (preparado) - Resiliencia (retry policies, circuit breaker)
- **Swagger/OpenAPI** - Documentación de la API
- **C# 12** - Lenguaje de programación

### Frontend
- **Angular 18+** - Framework de Google
- **TypeScript 5.9** - Lenguaje tipado
- **RxJS 7.8** - Programación reactiva
- **Signals** - Estado reactivo moderno (Angular 16+)
- **Standalone Components** - Arquitectura sin módulos (Angular 15+)
- **CSS puro** - Sin frameworks de estilos

## Arquitectura

```
┌─────────────┐         ┌──────────────┐         ┌─────────────────┐
│   Angular   │ ───────>│  .NET 8 BFF  │ ───────>│ Rick and Morty  │
│  Frontend   │ <───────│   Backend    │ <───────│      API        │
└─────────────┘         └──────────────┘         └─────────────────┘
```

### ¿Por qué BFF (Backend for Frontend)?

1. **Seguridad**: No exponer la API externa directamente al cliente
2. **Transformación de datos**: Adaptar la respuesta de la API a las necesidades del frontend
3. **Resiliencia**: Implementar retry policies y circuit breakers
4. **Caché**: Posibilidad de cachear respuestas
5. **Versionado**: Control de cambios sin afectar el frontend

## Requisitos Previos

- **Node.js** 18+ y npm
- **.NET SDK 8.0**
- **Angular CLI** 18+
- **Git**

## Instalación y Ejecución

### 1. Clonar el repositorio

```bash
git clone https://github.com/TU_USUARIO/PruebaTecnicaCarsales.git
cd PruebaTecnicaCarsales
```

### 2. Ejecutar el Backend

```bash
cd backend/RickAndMortyBFF
dotnet restore
dotnet run
```

El backend estará disponible en:
- API: `https://localhost:5001/api/Episodes`
- Swagger: `https://localhost:5001/swagger`
- Health Check: `https://localhost:5001/health`

### 3. Ejecutar el Frontend

```bash
cd frontend
npm install
npm start
```

El frontend estará disponible en: `http://localhost:4200`

## Estructura del Proyecto

```
PruebaTecnicaCarsales/
│
├── backend/
│   └── RickAndMortyBFF/
│       ├── Clients/           # HttpClients y acceso a APIs externas
│       ├── Services/          # Lógica del BFF: orquestación, reglas de presentación, paginación y mapping
│       ├── Controllers/       # API Controllers
│       ├── Contracts/         # Contratos de datos # DTOs expuestos al frontend # Modelos de deserialización API externa # Options Pattern (configuración tipada)
│       ├── Common/            # Cross-cutting concerns # ErrorResponse, Custom Exceptions # Error Handling Middleware
│       ├── Program.cs         # Entry point
│       ├── appsettings.json   # Configuration
│       └── BUENAS_PRACTICAS.md
│
└── frontend/
    ├── src/
    │   ├── app/
    │   │   ├── components/
    │   │   │   └── episode-list/
    │   │   ├── models/        # TypeScript Interfaces
    │   │   ├── services/      # HTTP Services
    │   │   └── app.ts        # Root Component
    │   ├── environments/      # Environment Config
    │   └── styles.css        # Global Styles
    ├── package.json
    └── BUENAS_PRACTICAS.md
```

## Características Implementadas

### Requisitos Generales ✅
- ✅ Paginación en listado de episodios
- ✅ Uso de SOLID y patrones de diseño
- ✅ Manejo de errores robusto
- ✅ Documentación completa
- ✅ Archivos de configuración
- ✅ Sin frameworks de CSS
- ✅ Filtros de búsqueda por nombre

### Backend ✅
- ✅ .NET 8
- ✅ Separación de lógica (Capas: Controllers, Services, DTOs, Models)
- ✅ Options Pattern para configuración
- ✅ DTOs para respuestas
- ✅ Manejo de errores centralizado (Middleware)
- ✅ Logging estructurado
- ✅ Preparado para políticas de resiliencia (Polly)
- ✅ Health Checks
- ✅ Documentación Swagger

### Frontend ✅
- ✅ Angular 18+
- ✅ Tipado estricto de variables
- ✅ Standalone components (Angular 15+)
- ✅ Signals para estado reactivo (Angular 16+)
- ✅ Control Flow syntax @if/@for (Angular 17+)
- ✅ inject() function para DI (Angular 14+)
- ✅ CSS Variables para temas
- ✅ Responsive design
- ✅ Accesibilidad (ARIA)

## Buenas Prácticas Aplicadas

### Backend (.NET 8)

#### Principios SOLID
- **S**ingle Responsibility: Cada clase tiene una única responsabilidad
- **O**pen/Closed: Extensible mediante interfaces
- **L**iskov Substitution: Implementaciones intercambiables
- **I**nterface Segregation: Interfaces específicas
- **D**ependency Inversion: Dependencias por abstracción

#### Patrones de Diseño
- **Options Pattern**: Configuración fuertemente tipada
- **DTO Pattern**: Separación de modelos de API
- **Mapper Pattern**: Conversión centralizada
- **Client/Service Pattern**: separación de orquestación y acceso externo
- **Middleware Pattern**: Cross-cutting concerns

#### Resiliencia (Polly)
- **Retry Policy**: Reintentos automáticos con backoff exponencial
- **Circuit Breaker**: Protección contra cascada de fallos

#### Otras Prácticas
- Custom Exceptions específicas del dominio
- Logging estructurado con placeholders
- Validación con Data Annotations
- Health Checks para monitoreo
- Constantes para evitar magic strings
- Documentación XML para Swagger

### Frontend (Angular 18+)

#### Características Modernas
- **Signals**: Estado reactivo más eficiente
- **Standalone Components**: Sin NgModules
- **Control Flow**: @if/@for/@defer syntax
- **inject()**: DI funcional
- **Computed Signals**: Valores derivados automáticos

#### Arquitectura
- Separación por capas (Components, Services, Models)
- Environment configuration
- RxJS para HTTP requests
- Error handling centralizado
- TypeScript strict mode

#### CSS y UX
- CSS Variables para temas consistentes
- Grid y Flexbox para layouts
- Mobile-first responsive design
- Animaciones suaves
- Loading states
- Error states
- Empty states

## API Endpoints

### GET /api/Episodes

Obtiene una lista paginada de episodios.

**Query Parameters:**
- `page` (int, opcional): Número de página (default: 1)
- `name` (string, opcional): Filtro por nombre

**Response 200 OK:**
```json
{
  "info": {
    "count": 51,
    "pages": 3,
    "nextPage": 2,
    "prevPage": null
  },
  "results": [
    {
      "id": 1,
      "name": "Pilot",
      "airDate": "December 2, 2013",
      "episodeCode": "S01E01",
      "characterCount": 19,
      "url": "https://rickandmortyapi.com/api/episode/1",
      "created": "2017-11-10T12:56:33.798Z"
    }
  ]
}
```

### GET /api/Episodes/{id}

Obtiene un episodio específico por ID.

**Response 200 OK:**
```json
{
  "id": 1,
  "name": "Pilot",
  "airDate": "December 2, 2013",
  "episodeCode": "S01E01",
  "characterCount": 19,
  "url": "https://rickandmortyapi.com/api/episode/1",
  "created": "2017-11-10T12:56:33.798Z"
}
```

**Response 404 Not Found:**
```json
{
  "error": "Episodio no encontrado",
  "message": "No se encontró el episodio con ID 999"
}
```

## Configuración

### Backend (appsettings.json)

```json
{
  "RickAndMortyApi": {
    "BaseUrl": "https://rickandmortyapi.com/api/",
    "TimeoutSeconds": 30,
    "RetryCount": 3
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:4200"]
  }
}
```

### Frontend (environment.ts)

```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:5001/api'
};
```

## Testing

### Backend
```bash
cd backend/RickAndMortyBFF
dotnet test
```

### Frontend
```bash
cd frontend
npm test
```

## Build para Producción

### Backend
```bash
cd backend/RickAndMortyBFF
dotnet publish -c Release
```

### Frontend
```bash
cd frontend
ng build --configuration production
```

## Capturas de Pantalla

### Lista de Episodios
![Episodes List](docs/screenshots/episodes-list.png)

### Búsqueda y Filtros
![Search](docs/screenshots/search.png)

### Paginación
![Pagination](docs/screenshots/pagination.png)

### Responsive Design
![Mobile](docs/screenshots/mobile.png)

## Documentación Adicional

- [Backend - Buenas Prácticas](backend/BUENAS_PRACTICAS.md)
- [Frontend - Buenas Prácticas](frontend/BUENAS_PRACTICAS.md)

## Autor

**Desarrollado para**: Prueba Técnica Carsales
**Stack**: .NET 8 + Angular 18+
**Arquitectura**: Backend for Frontend (BFF)

## Licencia

Este proyecto fue desarrollado como una prueba técnica y tiene como objetivo demostrar buenas prácticas, separación de responsabilidades y uso de tecnologías modernas en un contexto real de Backend for Frontend.


 
