using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DeveloperCodeTest.Models;
using DeveloperCodeTest.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DeveloperCodeTest.Pages
{
	public class IndexModel : PageModel
	{
		private readonly ICountryService _countryService;

		/// <summary>
		/// Initializes a new instance of the <see cref="IndexModel"/> class.
		/// </summary>
		/// <param name="countryService">Service used to retrieve country data.</param>
		public IndexModel(ICountryService countryService)
		{
			_countryService = countryService;
		}

		[Microsoft.AspNetCore.Mvc.BindProperty(SupportsGet = true)]
		public string Region { get; set; } = "Europe";

		public List<string> Regions { get; } = new List<string>
		{
			"Africa",
			"Americas",
			"Asia",
			"Europe",
			"Oceania",
			"Antarctic"
		};

		public List<Country> Countries { get; set; } = new List<Country>();

		/// <summary>
		/// Handles GET requests and loads the list of countries for the selected region.
		/// </summary>
		public async Task OnGetAsync()
		{
			if (string.IsNullOrWhiteSpace(Region))
			{
				Region = "Europe";
			}

			var results = await _countryService.GetAllAsync(Region);
			Countries = results?.ToList() ?? new List<Country>();
		}
	}
}
