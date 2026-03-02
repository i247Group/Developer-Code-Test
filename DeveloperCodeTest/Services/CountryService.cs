using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using DeveloperCodeTest.Models;
using Microsoft.Extensions.Configuration;

namespace DeveloperCodeTest.Services
{
public class CountryService : ICountryService
{
	private readonly HttpClient _httpClient;
	private readonly string _baseUrl;
	private readonly string _fields;

	/// <summary>
	/// Initializes a new instance of the <see cref="CountryService"/> class.
	/// </summary>
	/// <param name="httpClient">The HTTP client used to call the REST Countries API.</param>
	/// <param name="config">Application configuration for API settings.</param>
	public CountryService(HttpClient httpClient, IConfiguration config)
	{
		_httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
		_baseUrl = config["RestCountries:BaseUrl"] ?? string.Empty;
		_fields = config["RestCountries:Fields"] ?? string.Empty;
	}

	/// <summary>
	/// Gets all countries or countries for the specified region.
	/// </summary>
	/// <param name="region">Optional region name (e.g. "Europe").</param>
	/// <returns>Enumerable of <see cref="Country"/> instances.</returns>
	public async Task<IEnumerable<Country>> GetAllAsync(string region = null)
	{
		string url;
		if (string.IsNullOrWhiteSpace(region))
		{
			url = $"{_baseUrl}/all?fields={_fields}";
		}
		else
		{
			// region endpoint expects region name like "Europe", "Asia", etc.
			var encoded = Uri.EscapeDataString(region);
			url = $"{_baseUrl}/region/{encoded}?fields={_fields}";
		}

		var result = await _httpClient.GetFromJsonAsync<IEnumerable<Country>>(url);
		// Ensure a stable ordering by country name
		return result?.OrderBy(c => c.DisplayName) ?? Enumerable.Empty<Country>();
	}
}
}
