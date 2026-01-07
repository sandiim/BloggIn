namespace SimpleBlog.Models.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalPosts { get; set; }
    public int TotalComments { get; set; }
    public int TotalUsers { get; set; }
    public int TotalAdmins { get; set; }
    public List<Post> RecentPosts { get; set; } = new List<Post>();
    public List<Comment> RecentComments { get; set; } = new List<Comment>();
}
