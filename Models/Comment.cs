using System.ComponentModel.DataAnnotations;

namespace SimpleBlog.Models;

/// <summary>
/// Represents a comment on a blog post
/// </summary>
public class Comment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Comment content is required")]
    [StringLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters")]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Foreign key to the post
    /// </summary>
    [Required]
    public int PostId { get; set; }

    /// <summary>
    /// Navigation property to the post
    /// </summary>
    public virtual Post? Post { get; set; }

    /// <summary>
    /// Foreign key to the author (ApplicationUser)
    /// </summary>
    [Required]
    public string AuthorId { get; set; } = string.Empty;

    /// <summary>
    /// Navigation property to the author
    /// </summary>
    public virtual ApplicationUser? Author { get; set; }
}
