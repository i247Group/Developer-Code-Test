using System.IO;
using Markdig;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
// No IConfiguration required; README is located in the solution (parent) folder

namespace DeveloperCodeTest.Pages
{
	public class ReadmeModel : PageModel
	{
	private readonly IWebHostEnvironment _env;

		/// <summary>
		/// Initializes a new instance of the <see cref="ReadmeModel"/> class.
		/// </summary>
		/// <param name="env">Hosting environment used to locate content root.</param>
	public ReadmeModel(IWebHostEnvironment env)
	{
		_env = env;
	}

		public string ReadmeHtml { get; private set; } = string.Empty;

		/// <summary>
		/// Handles GET requests for the README page and renders README.md as HTML.
		/// </summary>
		public void OnGet()
		{
			// The README.md is located in the solution folder (parent of the project).
			var parent = Path.GetFullPath(Path.Combine(_env.ContentRootPath, ".."));
			var path = Path.Combine(parent, "README.md");

			if (!System.IO.File.Exists(path))
			{
				ReadmeHtml = "<p><em>README.md not found in solution root.</em></p>";
				return;
			}

			try
			{
				var markdown = System.IO.File.ReadAllText(path);
				// Convert markdown to HTML
				ReadmeHtml = Markdown.ToHtml(markdown ?? string.Empty);
			}
			catch (System.Exception ex)
			{
				// Fallback: render raw markdown inside a pre tag with HTML-encoding
				string markdown = string.Empty;
				try { markdown = System.IO.File.ReadAllText(path); } catch { }
				var encoded = System.Text.Encodings.Web.HtmlEncoder.Default.Encode(markdown ?? string.Empty);
				ReadmeHtml = $"<p><em>Markdown rendering failed: {System.Text.Encodings.Web.HtmlEncoder.Default.Encode(ex.Message)}</em></p><pre style=\"white-space:pre-wrap;\">{encoded}</pre>";
			}
		}
	}
}
