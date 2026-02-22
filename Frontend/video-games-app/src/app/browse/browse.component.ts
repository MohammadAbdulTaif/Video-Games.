import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { VideoGame } from '../models/video-game.model';
import { VideoGamesService } from '../services/video-games.service';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-browse',
  templateUrl: './browse.component.html',
  styleUrls: ['./browse.component.css']
})
export class BrowseComponent implements OnInit {
  videoGames: VideoGame[] = [];
  filteredGames: VideoGame[] = [];
  displayedGames: VideoGame[] = [];
  loading = true;
  error: string | null = null;

  Math = Math;

  searchTerm = '';
  selectedGenre = '';
  genres: string[] = [];

  sortBy = 'title';
  sortOrder: 'asc' | 'desc' = 'asc';

  currentPage = 1;
  pageSize = 10;
  totalPages = 1;

  constructor(
    private videoGamesService: VideoGamesService,
    public authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.loadGames();
  }

  loadGames(): void {
    this.loading = true;
    this.error = null;

    this.videoGamesService.getAllGames().subscribe({
      next: (games) => {
        this.videoGames = games;
        this.extractGenres();
        this.applyFiltersAndSort();
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading games:', err);
        this.error = 'Failed to load video games. Please try again later.';
        this.loading = false;
      }
    });
  }

  extractGenres(): void {
    const genreSet = new Set(this.videoGames.map(g => g.genre));
    this.genres = Array.from(genreSet).sort();
  }

  applyFiltersAndSort(): void {
    this.filteredGames = this.videoGames.filter(game => {
      const matchesSearch = !this.searchTerm || 
        game.title.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        game.publisher.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        game.developer.toLowerCase().includes(this.searchTerm.toLowerCase());
      
      const matchesGenre = !this.selectedGenre || game.genre === this.selectedGenre;
      
      return matchesSearch && matchesGenre;
    });

    this.filteredGames.sort((a, b) => {
      let comparison = 0;
      
      switch(this.sortBy) {
        case 'title':
          comparison = a.title.localeCompare(b.title);
          break;
        case 'rating':
          comparison = a.rating - b.rating;
          break;
        case 'releaseDate':
          comparison = new Date(a.releaseDate).getTime() - new Date(b.releaseDate).getTime();
          break;
        case 'genre':
          comparison = a.genre.localeCompare(b.genre);
          break;
      }
      
      return this.sortOrder === 'asc' ? comparison : -comparison;
    });

    this.totalPages = Math.ceil(this.filteredGames.length / this.pageSize);
    this.currentPage = Math.min(this.currentPage, Math.max(1, this.totalPages));
    this.updateDisplayedGames();
  }

  updateDisplayedGames(): void {
    const startIndex = (this.currentPage - 1) * this.pageSize;
    const endIndex = startIndex + this.pageSize;
    this.displayedGames = this.filteredGames.slice(startIndex, endIndex);
  }

  onSearchChange(): void {
    this.currentPage = 1;
    this.applyFiltersAndSort();
  }

  onGenreChange(): void {
    this.currentPage = 1;
    this.applyFiltersAndSort();
  }

  onSortChange(field: string): void {
    if (this.sortBy === field) {
      this.sortOrder = this.sortOrder === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortBy = field;
      this.sortOrder = 'asc';
    }
    this.applyFiltersAndSort();
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      this.updateDisplayedGames();
    }
  }

  getPageNumbers(): number[] {
    const pages: number[] = [];
    const maxPagesToShow = 5;
    let startPage = Math.max(1, this.currentPage - Math.floor(maxPagesToShow / 2));
    let endPage = Math.min(this.totalPages, startPage + maxPagesToShow - 1);
    
    if (endPage - startPage + 1 < maxPagesToShow) {
      startPage = Math.max(1, endPage - maxPagesToShow + 1);
    }
    
    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }
    
    return pages;
  }

  editGame(id: number): void {
    this.router.navigate(['/edit', id]);
  }

  deleteGame(id: number, title: string): void {
    if (confirm(`Are you sure you want to delete "${title}"?`)) {
      this.videoGamesService.deleteGame(id).subscribe({
        next: () => {
          this.loadGames();
        },
        error: (err) => {
          console.error('Error deleting game:', err);
          const errorMsg = err.error?.message || err.message || 'Failed to delete the game';
          if (err.status === 401) {
            alert('You must be logged in to delete games.');
          } else {
            alert(errorMsg);
          }
        }
      });
    }
  }

  createNewGame(): void {
    this.router.navigate(['/edit', 0]);
  }

  formatDate(date: string | Date): string {
    return new Date(date).toLocaleDateString();
  }
}
