# Buenas Prácticas Aplicadas en el Frontend Angular

Este documento describe todas las buenas prácticas de desarrollo aplicadas en el frontend.

## 1. Angular Moderno (v21)

### Standalone Components (Angular 15+)
**Archivos:** `components/episode-list/episode-list.component.ts`
- No requiere NgModule
- Imports explícitos y claros
- Mejor tree-shaking y lazy loading
- Reduce boilerplate code

```typescript
@Component({
  selector: 'app-episode-list',
  standalone: true,  // ← Component independiente
  imports: [CommonModule, FormsModule],  // ← Imports explícitos
  templateUrl: './episode-list.component.html',
  styleUrl: './episode-list.component.css'
})
```

### Signals (Angular 16+)
**Archivos:** `components/episode-list/episode-list.component.ts`
- Estado reactivo más simple que BehaviorSubject
- Change detection granular (mejor performance)
- API más intuitiva

```typescript
// Signal básico (mutable)
episodes = signal<Episode[]>([]);
currentPage = signal<number>(1);

// Computed signal (derivado automáticamente)
hasEpisodes = computed(() => this.episodes().length > 0);

// Actualización
this.episodes.set([...newEpisodes]);  // Reemplaza
this.currentPage.update(page => page + 1);  // Actualiza basado en valor anterior
```

**Beneficios:**
- Menos código que RxJS para estado local
- Actualización automática del template
- Performance mejorado vs zone.js tradicional

### Inject Function (Angular 14+)
**Archivos:** `services/episode.service.ts`
```typescript
private readonly http = inject(HttpClient);  // ← Más conciso
```

En lugar de:
```typescript
constructor(private http: HttpClient) {}  // ← Forma antigua
```

## 2. TypeScript Strict Mode

### Interfaces Fuertemente Tipadas
**Archivos:** `models/episode.model.ts`
- Todas las propiedades tipadas
- No uso de `any`
- Interfaces exportables y reutilizables

```typescript
export interface Episode {
  id: number;
  name: string;
  airDate: string;
  episodeCode: string;
  characterCount: number;
  url: string;
  created: string;
}
```

**Beneficios:**
- Errores detectados en compilación
- IntelliSense completo
- Refactoring seguro
- Documentación implícita

## 3. Arquitectura y Organización

### Estructura de Carpetas
```
src/
├── app/
│   ├── components/        # Componentes UI
│   │   └── episode-list/
│   ├── models/            # Interfaces y tipos
│   ├── services/          # Servicios HTTP
│   └── app.ts            # Componente raíz
├── environments/          # Configuración por entorno
└── styles.css            # Estilos globales
```

**Separación de responsabilidades:**
- **Components**: Presentación y lógica de UI
- **Services**: Lógica de negocio y comunicación HTTP
- **Models**: Contratos de datos
- **Environments**: Configuración

### Dependency Injection
**Archivos:** Todos los servicios y componentes
```typescript
@Injectable({
  providedIn: 'root'  // ← Singleton app-wide, lazy loaded
})
```

**Beneficios:**
- Servicios singleton automáticos
- Tree-shakeable (eliminados si no se usan)
- Fácil testing con mocks

## 4. RxJS y Programación Reactiva

### Observables para HTTP
**Archivos:** `services/episode.service.ts`
```typescript
getEpisodes(page: number = 1): Observable<PagedResponse<Episode>> {
  return this.http.get<PagedResponse<Episode>>(this.apiUrl, { params })
    .pipe(
      catchError(this.handleError)  // ← Manejo de errores centralizado
    );
}
```

**Beneficios:**
- Cancelación automática al destruir componente
- Composición de operadores (map, filter, retry, etc.)
- Lazy evaluation (no se ejecuta hasta subscribe)

### Error Handling Centralizado
```typescript
private handleError(error: HttpErrorResponse): Observable<never> {
  let errorMessage = 'Ha ocurrido un error desconocido';

  if (error.error instanceof ErrorEvent) {
    errorMessage = `Error: ${error.error.message}`;
  } else {
    errorMessage = error.error?.message || `Error ${error.status}`;
  }

  console.error('Error en EpisodeService:', errorMessage, error);
  return throwError(() => new Error(errorMessage));
}
```

## 5. Template Syntax Moderno

### Control Flow Syntax (Angular 17+)
**Archivos:** `components/episode-list/episode-list.component.html`

**Nuevo @if/@for/@defer:**
```html
@if (isLoading()) {
  <div class="loading">Loading...</div>
}

@for (episode of episodes(); track episode.id) {
  <article>{{ episode.name }}</article>
}
```

**En lugar de:**
```html
<div *ngIf="isLoading">Loading...</div>
<article *ngFor="let episode of episodes; trackBy: trackById">
  {{ episode.name }}
</article>
```

**Beneficios:**
- Más legible y menos verboso
- Mejor performance
- Type checking mejorado
- Menos errores comunes

### Accesibilidad (ARIA)
```html
<button
  aria-label="Previous page"
  [attr.aria-current]="page === currentPage() ? 'page' : null"
>
```

## 6. CSS Sin Frameworks

### CSS Variables (Custom Properties)
**Archivos:** `components/episode-list/episode-list.component.css`
```css
:host {
  --primary-color: #272b33;
  --primary-dark: #1a1d23;
  --border-radius: 12px;
}

.button {
  background-color: var(--primary-color);
  border-radius: var(--border-radius);
}
```

**Beneficios:**
- Temas consistentes
- Cambios globales desde un solo lugar
- Soporte para temas dinámicos
- Sin dependencias externas

### Layout Moderno
```css
/* Grid para layout responsivo */
.episodes-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 1.5rem;
}

/* Flexbox para componentes */
.search-box {
  display: flex;
  gap: 0.75rem;
}
```

### Mobile-First Responsive
```css
/* Base: estilos móviles */
.title {
  font-size: 2rem;
}

/* Tablets y desktop */
@media (min-width: 768px) {
  .title {
    font-size: 3rem;
  }
}
```

### Animaciones Suaves
```css
@keyframes fadeInUp {
  from {
    opacity: 0;
    transform: translateY(20px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.episode-card {
  animation: fadeInUp 0.5s ease both;
}
```

## 7. Performance Optimizations

### TrackBy en Loops
```html
@for (episode of episodes(); track episode.id) {
  <!-- Angular usa el id para optimizar re-renders -->
}
```

### Lazy Loading con @defer (Angular 17+)
```html
@defer (on viewport) {
  <heavy-component />
} @placeholder {
  <div>Loading...</div>
}
```

### OnPush Change Detection (Opcional)
```typescript
@Component({
  changeDetection: ChangeDetectionStrategy.OnPush  // Solo re-render cuando inputs cambian
})
```

## 8. Environment Configuration

**Archivos:** `environments/environment.ts`
```typescript
export const environment = {
  production: false,
  apiUrl: 'https://localhost:5001/api'
};
```

**Diferentes archivos por entorno:**
- `environment.ts` → Development
- `environment.prod.ts` → Production

**Uso:**
```typescript
import { environment } from '../../environments/environment';
const apiUrl = `${environment.apiUrl}/Episodes`;
```

## 9. Code Quality

### Prettier Integration
**Archivos:** `package.json`
```json
"prettier": {
  "printWidth": 100,
  "singleQuote": true
}
```

### Strict TypeScript
**Archivos:** `tsconfig.json`
```json
{
  "strict": true,
  "noImplicitAny": true,
  "strictNullChecks": true,
  "noImplicitReturns": true
}
```

## 10. UX Best Practices

### Loading States
```typescript
isLoading = signal<boolean>(false);
```
```html
@if (isLoading()) {
  <div class="spinner"></div>
}
```

### Error States
```typescript
errorMessage = signal<string | null>(null);
```
```html
@if (hasError()) {
  <div role="alert">{{ errorMessage() }}</div>
}
```

### Empty States
```html
@if (!hasEpisodes()) {
  <div class="empty-state">
    <p>No episodes found</p>
  </div>
}
```

### Scroll to Top
```typescript
private scrollToTop(): void {
  window.scrollTo({ top: 0, behavior: 'smooth' });
}
```

## 11. Semantic HTML

```html
<header>
  <h1>Title</h1>
</header>

<main>
  <section>
    <article>...</article>
  </section>
</main>

<nav aria-label="Pagination">
  <button>Previous</button>
</nav>
```

## 12. Computed Signals vs Methods

**✅ Usar Computed:**
```typescript
hasEpisodes = computed(() => this.episodes().length > 0);
```

**❌ No usar métodos en template:**
```html
<!-- Evitar: se ejecuta en cada change detection -->
<div *ngIf="getHasEpisodes()">...</div>

<!-- Usar: solo se recalcula cuando episodes cambia -->
<div *ngIf="hasEpisodes()">...</div>
```

## Resumen de Tecnologías Modernas

✅ **Angular 21** (última versión)
✅ **Standalone Components** (sin NgModule)
✅ **Signals** (estado reactivo moderno)
✅ **@if/@for/@defer** (control flow nuevo)
✅ **inject()** (DI funcional)
✅ **TypeScript Strict**
✅ **RxJS 7.8** (Observables)
✅ **CSS Grid & Flexbox**
✅ **CSS Variables**
✅ **Responsive Design**
✅ **Accesibilidad (ARIA)**
✅ **Error Handling robusto**
✅ **Loading States**