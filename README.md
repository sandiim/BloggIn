# SimpleBlog - ASP.NET Core MVC Blogging Platform

A full-featured blogging platform built with ASP.NET Core MVC, Entity Framework Core, and Bootstrap 5.

## 🌟 Features

### Public Features
- Browse all blog posts
- Read individual posts with comments
- Search and filter posts by title or content
- Responsive design for all devices

### Authenticated User Features
- User registration and login
- Create, edit, and delete personal posts
- Comment on posts
- Delete own comments

### Admin Features
- Admin dashboard with statistics
- Manage all posts (view, edit, delete)
- Manage users and assign roles
- View recent activity

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 9.0 MVC
- **Database**: SQLite (Entity Framework Core)
- **Authentication**: ASP.NET Core Identity
- **Frontend**: Bootstrap 5, Bootstrap Icons
- **ORM**: Entity Framework Core 9.0

## 📋 Prerequisites

- [.NET SDK 9.0+](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2023 or VS Code
- Basic knowledge of C# and ASP.NET Core MVC

## 🚀 Getting Started

### 1. Clone or Download the Project

```bash
cd C:\Users\user\.gemini\antigravity\scratch\SimpleBlog
```

### 2. Restore NuGet Packages

```bash
dotnet restore
```

### 3. Create Database and Apply Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Run the Application

```bash
dotnet run
```

The application will be available at:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`

## 👤 Default Credentials

The application seeds two default users:

### Admin Account
- **Email**: `admin@blog.com`
- **Password**: `Admin@123`
- **Role**: Admin

### Regular User Account
- **Email**: `user@blog.com`
- **Password**: `User@123`
- **Role**: User

> ⚠️ **Important**: Change these passwords immediately in a production environment!

## 📁 Project Structure

```
SimpleBlog/
├── Controllers/          # MVC Controllers
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── PostsController.cs
│   ├── CommentsController.cs
│   └── AdminController.cs
├── Models/              # Domain Models
│   ├── ApplicationUser.cs
│   ├── Post.cs
│   ├── Comment.cs
│   └── ViewModels/      # View Models
├── Views/               # Razor Views
│   ├── Home/
│   ├── Account/
│   ├── Posts/
│   ├── Admin/
│   └── Shared/
├── Data/                # Database Context and Seeding
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs
├── wwwroot/             # Static Files
│   ├── css/
│   └── js/
├── Program.cs           # Application Entry Point
└── appsettings.json     # Configuration
```

## 🔐 Security Features

- Password requirements (uppercase, lowercase, digit, special character, min 6 chars)
- Role-based authorization (Admin, User)
- Anti-forgery token validation
- Secure password hashing with Identity
- Authorization checks for post/comment ownership

## 📝 Usage Guide

### Creating a Post
1. Register or login to your account
2. Click "New Post" in the navigation bar
3. Enter title and content
4. Click "Publish Post"

### Commenting
1. Navigate to any post details page
2. Scroll to the comments section
3. Enter your comment and click "Post Comment"

### Admin Functions
1. Login with admin credentials
2. Access "Admin" menu in navigation
3. View dashboard statistics
4. Manage posts and users

## 🎨 Customization

### Changing Colors
Edit `wwwroot/css/site.css` and modify the CSS variables:

```css
:root {
    --primary-color: #0d6efd;
    --secondary-color: #6c757d;
    /* Add your custom colors */
}
```

### Database Configuration
Edit `appsettings.json` to change the database connection:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=SimpleBlog.db"
  }
}
```

## 🧪 Testing

### Manual Testing Checklist
- [ ] User registration works
- [ ] User login/logout works
- [ ] Create post (authenticated users)
- [ ] Edit own post
- [ ] Delete own post
- [ ] Add comment to post
- [ ] Delete own comment
- [ ] Search posts functionality
- [ ] Admin dashboard accessible
- [ ] Admin can manage all posts
- [ ] Admin can assign roles

## 🚢 Deployment

### Option 1: Azure App Service
1. Create an Azure App Service
2. Configure connection string for production database
3. Publish using Visual Studio or Azure CLI

### Option 2: Docker
```bash
# Build Docker image
docker build -t simpleblog .

# Run container
docker run -p 8080:80 simpleblog
```

### Option 3: Free Hosting
- [Railway.app](https://railway.app)
- [Render.com](https://render.com)
- [Fly.io](https://fly.io)

## 🔧 Troubleshooting

### Database Issues
```bash
# Delete database and recreate
rm SimpleBlog.db
dotnet ef database update
```

### Migration Issues
```bash
# Remove all migrations
dotnet ef migrations remove

# Create new migration
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Port Already in Use
Edit `Properties/launchSettings.json` to change the port numbers.

## 📚 Learning Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [ASP.NET Core Identity](https://docs.microsoft.com/aspnet/core/security/authentication/identity)
- [Bootstrap 5 Documentation](https://getbootstrap.com/docs/5.3)

## 🎯 Future Enhancements

- [ ] Add tags and categories for posts
- [ ] Implement markdown support
- [ ] Add image upload functionality
- [ ] Create REST API endpoints
- [ ] Add post likes/reactions
- [ ] Implement email confirmation
- [ ] Add password reset functionality
- [ ] Create user profiles
- [ ] Add pagination for posts
- [ ] Implement rich text editor

## 📄 License

This project is open source and available for educational purposes.

## 🤝 Contributing

Contributions, issues, and feature requests are welcome!

## 👨‍💻 Author

Sandi Mohamed.
Built with ❤️ using ASP.NET Core MVC

---

**Happy Blogging! 📝**
