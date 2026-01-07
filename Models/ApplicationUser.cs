using Microsoft.AspNetCore.Identity;

namespace SimpleBlog.Models;

/// <summary>
/// Extended IdentityUser with additional properties for the blog application
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Display name shown on posts and comments
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Navigation property for user's posts
    /// </summary>
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    /// <summary>
    /// Navigation property for user's comments
    /// </summary>
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
