using Microsoft.AspNetCore.Identity;
using SimpleBlog.Models;

namespace SimpleBlog.Data;

/// <summary>
/// Database initializer for seeding roles, admin user, and sample data
/// </summary>
public static class DbInitializer
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Seed roles
        string[] roleNames = { "Admin", "User" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Seed admin user
        var adminEmail = "admin@blog.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                DisplayName = "Administrator",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Seed sample user
        var userEmail = "user@blog.com";
        var sampleUser = await userManager.FindByEmailAsync(userEmail);
        
        if (sampleUser == null)
        {
            sampleUser = new ApplicationUser
            {
                UserName = userEmail,
                Email = userEmail,
                DisplayName = "John Doe",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(sampleUser, "User@123");
            
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(sampleUser, "User");
            }
        }

        // Seed sample posts if none exist
        if (!context.Posts.Any())
        {
            var posts = new List<Post>
            {
                new Post
                {
                    Title = "Welcome to SimpleBlog!",
                    Content = "This is the first post on our new blogging platform. SimpleBlog is built with ASP.NET Core MVC and demonstrates modern web development practices including authentication, authorization, and CRUD operations. Feel free to explore, create your own posts, and leave comments!",
                    AuthorId = adminUser!.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new Post
                {
                    Title = "Getting Started with ASP.NET Core",
                    Content = "ASP.NET Core is a cross-platform, high-performance framework for building modern, cloud-based, Internet-connected applications. In this post, we'll explore the key features that make ASP.NET Core a great choice for web development. From dependency injection to middleware pipelines, ASP.NET Core provides everything you need to build robust applications.",
                    AuthorId = adminUser!.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-3),
                    UpdatedAt = DateTime.UtcNow.AddDays(-3)
                },
                new Post
                {
                    Title = "Understanding Entity Framework Core",
                    Content = "Entity Framework Core is a modern object-database mapper for .NET. It supports LINQ queries, change tracking, updates, and schema migrations. EF Core works with SQL Server, Azure SQL Database, SQLite, Azure Cosmos DB, MySQL, PostgreSQL, and other databases through a provider plugin API. This post covers the basics of working with EF Core in your applications.",
                    AuthorId = sampleUser!.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-2),
                    UpdatedAt = DateTime.UtcNow.AddDays(-2)
                },
                new Post
                {
                    Title = "Building Secure Web Applications",
                    Content = "Security is paramount in modern web applications. ASP.NET Core Identity provides a robust authentication and authorization system. In this post, we discuss best practices for securing your applications, including password policies, role-based authorization, and protecting against common vulnerabilities like SQL injection and cross-site scripting (XSS).",
                    AuthorId = sampleUser!.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-1),
                    UpdatedAt = DateTime.UtcNow.AddDays(-1)
                },
                new Post
                {
                    Title = "The Power of Bootstrap 5",
                    Content = "Bootstrap 5 is the latest version of the world's most popular front-end component library. With improved customization options, enhanced grid system, and removal of jQuery dependency, Bootstrap 5 makes it easier than ever to create responsive, mobile-first websites. This blog uses Bootstrap 5 for its clean and modern interface.",
                    AuthorId = adminUser!.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.Posts.AddRange(posts);
            await context.SaveChangesAsync();

            // Seed sample comments
            var firstPost = posts[0];
            var comments = new List<Comment>
            {
                new Comment
                {
                    Content = "Great platform! Looking forward to sharing my thoughts here.",
                    PostId = firstPost.Id,
                    AuthorId = sampleUser!.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-4)
                },
                new Comment
                {
                    Content = "Thanks for creating this! The interface is very clean and user-friendly.",
                    PostId = firstPost.Id,
                    AuthorId = sampleUser!.Id,
                    CreatedAt = DateTime.UtcNow.AddDays(-3)
                }
            };

            context.Comments.AddRange(comments);
            await context.SaveChangesAsync();
        }
    }
}
