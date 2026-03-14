using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using comp4513_blog_site.Data;
using comp4513_blog_site.Models;

namespace comp4513_blog_site.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly comp4513_blog_site.Data.BlogContext _context;

        public IndexModel(comp4513_blog_site.Data.BlogContext context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Category = await _context.Categories.ToListAsync();
        }
    }
}
