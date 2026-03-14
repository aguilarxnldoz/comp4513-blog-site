using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using comp4513_blog_site.Data;
using comp4513_blog_site.Models;

namespace comp4513_blog_site.Pages.Posts
{
    public class DetailsModel : PageModel
    {
        private readonly comp4513_blog_site.Data.BlogContext _context;

        public DetailsModel(comp4513_blog_site.Data.BlogContext context)
        {
            _context = context;
        }

        public Post Post { get; set; } = default!;
        public IList<Post> RelatedPosts { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var post = await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (post is not null)
            {
                Post = post;

                RelatedPosts = await _context.Posts
                    .Where(p => p.CategoryId == post.CategoryId && p.Id != post.Id)
                    .ToListAsync();

                return Page();
            }

            return NotFound();
        }
    }
}
