using System.ComponentModel.DataAnnotations;

namespace VideoGamesAPI.Models;

public class VideoGame
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Publisher is required")]
    [StringLength(100, ErrorMessage = "Publisher cannot exceed 100 characters")]
    public string Publisher { get; set; } = string.Empty;

    [Required(ErrorMessage = "Developer is required")]
    [StringLength(100, ErrorMessage = "Developer cannot exceed 100 characters")]
    public string Developer { get; set; } = string.Empty;

    [Required(ErrorMessage = "Genre is required")]
    [StringLength(50, ErrorMessage = "Genre cannot exceed 50 characters")]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Platform is required")]
    [StringLength(50, ErrorMessage = "Platform cannot exceed 50 characters")]
    public string Platform { get; set; } = string.Empty;

    [Required(ErrorMessage = "Release date is required")]
    public DateTime ReleaseDate { get; set; }

    [Required(ErrorMessage = "Rating is required")]
    [Range(0, 10, ErrorMessage = "Rating must be between 0 and 10")]
    public decimal Rating { get; set; }
}
