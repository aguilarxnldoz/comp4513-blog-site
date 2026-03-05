using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace comp4513_blog_site.Pages;

public class ExampleModel : PageModel
{

	public string Name {get; set;} = "ZZ";
	public void OnGet()
	{
		ViewData["Date"] = DateTime.Today.ToString("dddd, MM yyyy");	
	}
}

// public IActionResult OnPost()
// {
// 	return Page();
// }