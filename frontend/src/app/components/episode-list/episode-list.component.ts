/*
 * BUENAS PRÁCTICAS APLICADAS EN ESTE COMPONENTE:
 *
 * 1. SIGNALS (Angular 16+):
 *    - Estado reactivo más simple que RxJS para datos síncronos
 *    - Mejor performance con change detection granular
 *    - signal() para estado mutable, computed() para derivados
 *
 * 2. STANDALONE COMPONENTS (Angular 15+):
 *    - No requiere NgModule
 *    - Imports explícitos y claros
 *    - Mejor tree-shaking
 *
 * 3. COMPUTED SIGNALS:
 *    - hasEpisodes, hasError calculados automáticamente
 *    - Se actualizan solo cuando sus dependencias cambian
 *
 * 4. LIFECYCLE HOOKS:
 *    - OnInit para carga inicial de datos
 *    - OnDestroy para limpieza (aunque signals se limpian automáticamente)
 *
 * 5. ERROR HANDLING:
 *    - Estado de error separado del estado de datos
 *    - Mensajes claros para el usuario
 *
 * 6. LOADING STATES:
 *    - Signal isLoading para mostrar spinners
 *    - Mejora UX durante las peticiones
 */

import { Component, OnInit, signal, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EpisodeService } from '../../services/episode.service';
import { Episode, PagedResponse } from '../../models/episode.model';

@Component({
  selector: 'app-episode-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './episode-list.component.html',
  styleUrl: './episode-list.component.css'
})
export class EpisodeListComponent implements OnInit {
  private readonly episodeService = inject(EpisodeService);

  // Signals para manejo de estado reactivo
  episodes = signal<Episode[]>([]);
  currentPage = signal<number>(1);
  totalPages = signal<number>(0);
  isLoading = signal<boolean>(false);
  errorMessage = signal<string | null>(null);
  searchTerm = signal<string>('');

  // Computed signals (se recalculan automáticamente)
  hasEpisodes = computed(() => this.episodes().length > 0);
  hasError = computed(() => this.errorMessage() !== null);
  hasPreviousPage = computed(() => this.currentPage() > 1);
  hasNextPage = computed(() => this.currentPage() < this.totalPages());

  ngOnInit(): void {
    this.loadEpisodes();
  }

  /**
   * Carga los episodios de la página actual
   */
  loadEpisodes(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    const searchValue = this.searchTerm().trim() || undefined;

    this.episodeService.getEpisodes(this.currentPage(), searchValue)
      .subscribe({
        next: (response: PagedResponse<Episode>) => {
          this.episodes.set(response.results);
          this.totalPages.set(response.info.pages);
          this.isLoading.set(false);
        },
        error: (error: Error) => {
          this.errorMessage.set(error.message);
          this.episodes.set([]);
          this.isLoading.set(false);
        }
      });
  }

  /**
   * Navega a la página anterior
   */
  previousPage(): void {
    if (this.hasPreviousPage()) {
      this.currentPage.update(page => page - 1);
      this.loadEpisodes();
      this.scrollToTop();
    }
  }

  /**
   * Navega a la página siguiente
   */
  nextPage(): void {
    if (this.hasNextPage()) {
      this.currentPage.update(page => page + 1);
      this.loadEpisodes();
      this.scrollToTop();
    }
  }

  /**
   * Va a una página específica
   */
  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages()) {
      this.currentPage.set(page);
      this.loadEpisodes();
      this.scrollToTop();
    }
  }

  /**
   * Busca episodios por nombre
   */
  onSearch(): void {
    this.currentPage.set(1); // Resetear a la primera página
    this.loadEpisodes();
  }

  /**
   * Limpia el filtro de búsqueda
   */
  clearSearch(): void {
    this.searchTerm.set('');
    this.currentPage.set(1);
    this.loadEpisodes();
  }

  /**
   * Scroll al inicio de la página
   */
  private scrollToTop(): void {
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  /**
   * Obtiene el rango de páginas para mostrar en la paginación
   */
  getPageRange(): number[] {
    const current = this.currentPage();
    const total = this.totalPages();
    const range: number[] = [];

    // Mostrar máximo 5 páginas
    let start = Math.max(1, current - 2);
    let end = Math.min(total, start + 4);

    // Ajustar si estamos cerca del final
    if (end - start < 4) {
      start = Math.max(1, end - 4);
    }

    for (let i = start; i <= end; i++) {
      range.push(i);
    }

    return range;
  }
}
