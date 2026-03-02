using System.Collections.Generic;
using System.Threading.Tasks;
using DeveloperCodeTest.Models;

namespace DeveloperCodeTest.Services
{
	public interface ICountryService
	{
		/// <summary>
		/// Retrieves countries. If <paramref name="region"/> is provided, returns only countries in that region.
		/// </summary>
		/// <param name="region">Optional region name (e.g. "Europe").</param>
		/// <returns>Sequence of <see cref="Country"/> objects.</returns>
		Task<IEnumerable<Country>> GetAllAsync(string region = null);
	}
}
