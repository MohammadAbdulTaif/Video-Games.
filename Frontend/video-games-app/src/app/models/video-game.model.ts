export interface VideoGame {
  id: number;
  title: string;
  publisher: string;
  developer: string;
  genre: string;
  platform: string;
  releaseDate: string | Date;
  rating: number;
}
