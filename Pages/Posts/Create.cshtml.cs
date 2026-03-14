using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using comp4513_blog_site.Data;
using comp4513_blog_site.Models;

namespace comp4513_blog_site.Pages.Posts
{
    public class CreateModel : PageModel
    {
        private readonly comp4513_blog_site.Data.BlogContext _context;

        public CreateModel(comp4513_blog_site.Data.BlogContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CreatePostInput Input { get; set; } = default!;

        public SelectList AuthorOptions { get; set; } = default!;

        public SelectList CategoryOptions { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public IActionResult OnGet()
        {
            AuthorOptions = new SelectList(_context.Authors, nameof(Author.Id), nameof(Author.Name));
            CategoryOptions = new SelectList(_context.Categories, nameof(Category.Id), nameof(Category.Name));
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                AuthorOptions = new SelectList(_context.Authors, nameof(Author.Id), nameof(Author.Name));
                CategoryOptions = new SelectList(_context.Categories, nameof(Category.Id), nameof(Category.Name));
                return Page();
            }

            var newPost = new Post
            {
                Title = Input.Title,
                Content = Input.Content,
                AuthorId = Input.AuthorId,
                CategoryId = Input.CategoryId
            };

            _context.Posts.Add(newPost);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Index");
        }
    }
}
