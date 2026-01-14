using feane.Models;
using feane.Models.ViewModels;
using feane.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class BlogController : Controller
{
    private readonly FeaneContext _context;

    public BlogController(FeaneContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _context.Blogs
            .OrderByDescending(x => x.CreatedDate)
            .Select(b => new BlogListVM
            {
                Blog = b,
                ViewCount = _context.BlogViews.Count(v => v.BlogId == b.BlogId),
                ReactionCount = _context.BlogReactions.Count(r => r.BlogId == b.BlogId)
            })
            .ToListAsync();

        return View(data);
    }


    public async Task<IActionResult> Detail(int id)
    {
        var blog = await _context.Blogs
            .FirstOrDefaultAsync(x => x.BlogId == id);

        if (blog == null)
            return NotFound();

        var view = new BlogView
        {
            BlogId = id,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };
        _context.BlogViews.Add(view);
        await _context.SaveChangesAsync();

        ViewBag.ViewCount = await _context.BlogViews
            .CountAsync(x => x.BlogId == id);

        ViewBag.ReactionCount = await _context.BlogReactions
             .Where(x => x.BlogId == id)
             .GroupBy(x => x.ReactionType)
             .ToDictionaryAsync(g => g.Key, g => g.Count());


        ViewBag.UserReaction = User.Identity.IsAuthenticated
            ? await _context.BlogReactions
                .FirstOrDefaultAsync(x =>
                    x.BlogId == id &&
                    x.CreatedBy == User.Identity.Name)
            : null;
        
        ViewBag.Comments = await _context.BlogComments
            .Where(c => c.BlogId == id && c.ParentCommentId == null)
            .OrderByDescending(c => c.CreatedDate)
            .Include(c => c.Account)
            .ToListAsync();


        return View("BlogDetail", blog);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(int blogId, string content)
    {
        if (!User.Identity.IsAuthenticated)
            return RedirectToAction("Login", "Account");

        if (string.IsNullOrWhiteSpace(content))
            return RedirectToAction("Detail", new { id = blogId });

        int accountId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        _context.BlogComments.Add(new BlogComment
        {
            BlogId = blogId,
            AccountId = accountId,
            Content = content,
            CreatedDate = DateTime.Now
        });

        await _context.SaveChangesAsync();

        return RedirectToAction("Detail", new { id = blogId });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> React(int blogId, string type)
    {
        if (!User.Identity.IsAuthenticated)
            return RedirectToAction("Login", "Account");

        string username = User.Identity.Name;
        var existingReaction = await _context.BlogReactions
            .FirstOrDefaultAsync(x =>
                x.BlogId == blogId &&
                x.CreatedBy == username);

        if (existingReaction != null && existingReaction.ReactionType == type)
        {
            return RedirectToAction("Detail", new { id = blogId });
        }

        if (existingReaction != null)
        {
            _context.BlogReactions.Remove(existingReaction);
        }

        _context.BlogReactions.Add(new BlogReaction
        {
            BlogId = blogId,
            ReactionType = type,
            CreatedBy = username,
            CreatedDate = DateTime.Now
        });

        await _context.SaveChangesAsync();

        return RedirectToAction("Detail", new { id = blogId });
    }

    
}


