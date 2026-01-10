import { Component } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { EpisodeListComponent } from './components/episode-list/episode-list.component';

@Component({
  selector: 'app-root',
  imports: [EpisodeListComponent],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}
