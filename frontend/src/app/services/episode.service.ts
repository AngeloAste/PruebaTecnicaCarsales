/*
 * BUENAS PRÁCTICAS APLICADAS EN ESTE SERVICIO:
 *
 * 1. DEPENDENCY INJECTION:
 *    - inject() function (Angular 14+) en lugar de constructor
 *    - Más moderno y conciso
 *
 * 2. OBSERVABLES (RxJS):
 *    - Manejo reactivo de peticiones HTTP
 *    - Permite cancelación, retry, y composición de streams
 *
 * 3. ERROR HANDLING:
 *    - catchError para manejar errores HTTP
 *    - throwError para propagar errores manejados
 *
 * 4. ENVIRONMENT CONFIGURATION:
 *    - URL base desde environment.ts
 *    - Facilita cambio entre dev/prod
 *
 * 5. STRONG TYPING:
 *    - Todas las respuestas tipadas con interfaces
 *    - Type safety en toda la aplicación
 */

import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Episode, PagedResponse } from '../models/episode.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root' // Singleton en toda la aplicación
})
export class EpisodeService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Episodes`;

  /**
   * Obtiene una lista paginada de episodios
   * @param page Número de página (por defecto 1)
   * @param name Filtro opcional por nombre
   * @returns Observable con la respuesta paginada
   */
  getEpisodes(page: number = 1, name?: string): Observable<PagedResponse<Episode>> {
    let params = new HttpParams().set('page', page.toString());

    if (name && name.trim()) {
      params = params.set('name', name.trim());
    }

    return this.http.get<PagedResponse<Episode>>(this.apiUrl, { params })
      .pipe(
        catchError(this.handleError)
      );
  }

  /**
   * Obtiene un episodio específico por ID
   * @param id ID del episodio
   * @returns Observable con el episodio
   */
  getEpisodeById(id: number): Observable<Episode> {
    return this.http.get<Episode>(`${this.apiUrl}/${id}`)
      .pipe(
        catchError(this.handleError)
      );
  }

  /**
   * Maneja errores HTTP de forma centralizada
   * @param error Error HTTP
   * @returns Observable que emite el error
   */
  private handleError(error: HttpErrorResponse): Observable<never> {
    let errorMessage = 'Ha ocurrido un error desconocido';

    if (error.error instanceof ErrorEvent) {
      // Error del cliente
      errorMessage = `Error: ${error.error.message}`;
    } else {
      // Error del servidor
      errorMessage = error.error?.message || `Error ${error.status}: ${error.statusText}`;
    }

    console.error('Error en EpisodeService:', errorMessage, error);
    return throwError(() => new Error(errorMessage));
  }
}
