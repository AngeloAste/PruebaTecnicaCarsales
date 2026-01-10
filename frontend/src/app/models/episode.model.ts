/*
 * ═══════════════════════════════════════════════════════════════════════════
 * MODELOS Y INTERFACES - BUENAS PRÁCTICAS APLICADAS
 * ═══════════════════════════════════════════════════════════════════════════
 *
 * BUENA PRÁCTICA: Interfaces y Tipado Estricto
 *
 * TypeScript permite definir contratos de datos claros.
 * Estas interfaces coinciden exactamente con los DTOs del backend.
 *
 * Beneficios:
 * 1. TYPE SAFETY:
 *    - Errores detectados en tiempo de compilación, no en runtime
 *    - El compilador valida que las propiedades existan y sean del tipo correcto
 *    - Evita typos en nombres de propiedades
 *
 * 2. INTELLISENSE:
 *    - Autocompletado completo en el IDE
 *    - Documentación inline de propiedades
 *    - Navegación rápida a definiciones
 *
 * 3. DOCUMENTACIÓN:
 *    - Las interfaces sirven como documentación viva del contrato
 *    - No se desactualiza porque el código ES la documentación
 *    - Onboarding más rápido para nuevos desarrolladores
 *
 * 4. REFACTORING SEGURO:
 *    - Cambios de nombre propagados automáticamente
 *    - El compilador encuentra todos los usos
 *    - Menos bugs en producción
 *
 * 5. CONTRATOS DE API:
 *    - Sincronización con el backend
 *    - Si el backend cambia un DTO, el frontend falla en compilación
 *    - Catch errors early, no en producción
 *
 * ═══════════════════════════════════════════════════════════════════════════
 */

/**
 * Modelo de episodio que coincide con EpisodeDto del backend
 */
export interface Episode {
  id: number;
  name: string;
  airDate: string;
  episodeCode: string;
  characterCount: number;
  url: string;
  created: string;
}

/**
 * Información de paginación
 */
export interface PageInfo {
  count: number;
  pages: number;
  nextPage: number | null;
  prevPage: number | null;
}

/**
 * Respuesta paginada genérica
 */
export interface PagedResponse<T> {
  info: PageInfo;
  results: T[];
}

/**
 * Respuesta de error del API
 */
export interface ApiError {
  error: string;
  message: string;
  details?: string;
}
