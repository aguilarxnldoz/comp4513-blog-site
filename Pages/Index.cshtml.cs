using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using comp4513_blog_site.Data;
using comp4513_blog_site.Models;

namespace comp4513_blog_site.Pages;

public class IndexModel : PageModel
{

    private readonly BlogContext _context;

    public IndexModel(BlogContext context)
    {
        _context = context;
    }

    public IList<Post> Posts { get; set; } = default!;
    public IList<Category> Categories { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Posts = await _context.Posts
            .Include(p => p.Author)
            .Include(p => p.Category)
            .ToListAsync();

        Categories = await _context.Categories
            .Include(c => c.Posts)
            .ToListAsync();
    }

}
