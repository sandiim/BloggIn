using System.ComponentModel.DataAnnotations;

namespace SimpleBlog.Models;

/// <summary>
/// Represents a blog post
/// </summary>
public class Post
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content is required")]
    [StringLength(10000, ErrorMessage = "Content cannot exceed 10000 characters")]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Foreign key to the author (ApplicationUser)
    /// </summary>
    [Required]
    public string AuthorId { get; set; } = string.Empty;

    /// <summary>
    /// Navigation property to the author
    /// </summary>
    public virtual ApplicationUser? Author { get; set; }

    /// <summary>
    /// Navigation property for comments on this post
    /// </summary>
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
