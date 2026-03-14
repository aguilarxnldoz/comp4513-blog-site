using Microsoft.EntityFrameworkCore;
namespace comp4513_blog_site.Models;

public class Post
{
	public int Id {get; set;}
	public string Title {get; set;} = string.Empty;
	public string Content {get; set;} = string.Empty;
	public string Excerpt => Content.Length > 100 ? Content.Substring(0, 100) + "..." : Content;

	public int AuthorId { get; set; }
	public Author Author { get; set; } = default!;

	public int CategoryId { get; set; }
	public Category Category { get; set; } = default!;
}
