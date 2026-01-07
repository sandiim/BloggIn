using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimpleBlog.Data;
using SimpleBlog.Models;

namespace SimpleBlog.Controllers;

public class PostsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PostsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: Posts
    public async Task<IActionResult> Index(string? searchString)
    {
        var posts = _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Comments)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            posts = posts.Where(p => 
                p.Title.Contains(searchString) || 
                p.Content.Contains(searchString));
            
            ViewData["SearchString"] = searchString;
        }

        var postList = await posts
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(postList);
    }

    // GET: Posts/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var post = await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Comments)
                .ThenInclude(c => c.Author)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        return View(post);
    }

    // GET: Posts/Create
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Posts/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(SimpleBlog.Models.ViewModels.CreatePostViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            var post = new Post
            {
                Title = model.Title,
                Content = model.Content,
                AuthorId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Add(post);
            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Post created successfully!";
            return RedirectToAction(nameof(Details), new { id = post.Id });
        }
        
        return View(model);
    }

    // GET: Posts/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var post = await _context.Posts.FindAsync(id);
        if (post == null)
        {
            return NotFound();
        }

        // Check if user is the author or admin
        var user = await _userManager.GetUserAsync(User);
        if (user == null || (post.AuthorId != user.Id && !User.IsInRole("Admin")))
        {
            return Forbid();
        }

        return View(post);
    }

    // POST: Posts/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,AuthorId,CreatedAt")] Post post)
    {
        if (id != post.Id)
        {
            return NotFound();
        }

        // Check if user is the author or admin
        var user = await _userManager.GetUserAsync(User);
        if (user == null || (post.AuthorId != user.Id && !User.IsInRole("Admin")))
        {
            return Forbid();
        }

        if (ModelState.IsValid)
        {
            try
            {
                post.UpdatedAt = DateTime.UtcNow;
                _context.Update(post);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = "Post updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PostExists(post.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Details), new { id = post.Id });
        }
        
        return View(post);
    }

    // GET: Posts/Delete/5
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var post = await _context.Posts
            .Include(p => p.Author)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (post == null)
        {
            return NotFound();
        }

        // Check if user is the author or admin
        var user = await _userManager.GetUserAsync(User);
        if (user == null || (post.AuthorId != user.Id && !User.IsInRole("Admin")))
        {
            return Forbid();
        }

        return View(post);
    }

    // POST: Posts/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var post = await _context.Posts.FindAsync(id);
        
        if (post == null)
        {
            return NotFound();
        }

        // Check if user is the author or admin
        var user = await _userManager.GetUserAsync(User);
        if (user == null || (post.AuthorId != user.Id && !User.IsInRole("Admin")))
        {
            return Forbid();
        }

        _context.Posts.Remove(post);
        await _context.SaveChangesAsync();
        
        TempData["SuccessMessage"] = "Post deleted successfully!";
        return RedirectToAction(nameof(Index));
    }

    private bool PostExists(int id)
    {
        return _context.Posts.Any(e => e.Id == id);
    }
}
