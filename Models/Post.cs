using Microsoft.EntityFrameworkCore;
namespace comp4513_blog_site.Models;

public class Post
{
	public int Id {get; set;}
	public string Title {get; set;} = string.Empty;
	public string Content {get; set;} = string.Empty;

}

