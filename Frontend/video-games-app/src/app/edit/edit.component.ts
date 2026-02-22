import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { VideoGame } from '../models/video-game.model';
import { VideoGamesService } from '../services/video-games.service';

@Component({
  selector: 'app-edit',
  templateUrl: './edit.component.html',
  styleUrls: ['./edit.component.css']
})
export class EditComponent implements OnInit {
  game: VideoGame = {
    id: 0,
    title: '',
    publisher: '',
    developer: '',
    genre: '',
    platform: '',
    releaseDate: new Date().toISOString().split('T')[0],
    rating: 0
  };

  isNewGame = true;
  loading = false;
  saving = false;
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private videoGamesService: VideoGamesService
  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    
    if (id && id > 0) {
      this.isNewGame = false;
      this.loadGame(id);
    }
  }

  loadGame(id: number): void {
    this.loading = true;
    this.error = null;

    this.videoGamesService.getGameById(id).subscribe({
      next: (game) => {
        this.game = {
          ...game,
          releaseDate: new Date(game.releaseDate).toISOString().split('T')[0]
        };
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading game:', err);
        this.error = 'Failed to load game details.';
        this.loading = false;
      }
    });
  }

  saveGame(): void {
    if (!this.validateForm()) {
      return;
    }

    this.saving = true;
    this.error = null;

    const gameToSave: VideoGame = {
      ...this.game,
      releaseDate: new Date(this.game.releaseDate)
    };

    if (this.isNewGame) {
      this.videoGamesService.createGame(gameToSave).subscribe({
        next: () => {
          this.saving = false;
          this.router.navigate(['/browse']);
        },
        error: (err: any) => {
          console.error('Error saving game:', err);
          this.error = 'Failed to save game. Please try again.';
          this.saving = false;
        }
      });
    } else {
      this.videoGamesService.updateGame(this.game.id, gameToSave).subscribe({
        next: () => {
          this.saving = false;
          this.router.navigate(['/browse']);
        },
        error: (err: any) => {
          console.error('Error saving game:', err);
          this.error = 'Failed to save game. Please try again.';
          this.saving = false;
        }
      });
    }
  }

  validateForm(): boolean {
    if (!this.game.title.trim()) {
      this.error = 'Title is required.';
      return false;
    }
    if (!this.game.publisher.trim()) {
      this.error = 'Publisher is required.';
      return false;
    }
    if (!this.game.developer.trim()) {
      this.error = 'Developer is required.';
      return false;
    }
    if (!this.game.genre.trim()) {
      this.error = 'Genre is required.';
      return false;
    }
    if (!this.game.platform.trim()) {
      this.error = 'Platform is required.';
      return false;
    }
    if (this.game.rating < 0 || this.game.rating > 10) {
      this.error = 'Rating must be between 0 and 10.';
      return false;
    }
    return true;
  }

  cancel(): void {
    this.router.navigate(['/browse']);
  }
}
