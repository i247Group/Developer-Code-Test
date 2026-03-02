using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace DeveloperCodeTest.Models
{
	public class Country
	{
		[JsonPropertyName("name")]
		public NameInfo Name { get; set; }

		[JsonPropertyName("cca2")]
		public string Cca2 { get; set; }

		[JsonPropertyName("flags")]
		public FlagInfo Flags { get; set; }

		[JsonPropertyName("capital")]
		public List<string> Capital { get; set; }

		[JsonPropertyName("currencies")]
		public Dictionary<string, CurrencyInfo> Currencies { get; set; }

		[JsonPropertyName("languages")]
		public Dictionary<string, string> Languages { get; set; }

		public string DisplayName => Name?.Common ?? string.Empty;

		public string NativeNames => Name?.NativeName != null
			? string.Join(", ", Name.NativeName.Values.Select(n => n.Common))
			: string.Empty;

		public string CapitalDisplay => (Capital != null && Capital.Count > 0) ? Capital[0] : "-";

		public string CurrenciesDisplay => Currencies != null && Currencies.Count > 0
			? string.Join(", ", Currencies.Values.Select(c => c.Name + (string.IsNullOrWhiteSpace(c.Symbol) ? string.Empty : $" ({c.Symbol})")))
			: "-";

		public string LanguagesDisplay => Languages != null && Languages.Count > 0
			? Languages.Values.FirstOrDefault() ?? "-"
			: "-";

		public string FlagUrl => Flags?.Png ?? Flags?.Svg;
	}

	public class NameInfo
	{
		[JsonPropertyName("common")]
		public string Common { get; set; }

		[JsonPropertyName("official")]
		public string Official { get; set; }

		[JsonPropertyName("nativeName")]
		public Dictionary<string, NativeNameInfo> NativeName { get; set; }
	}

	public class NativeNameInfo
	{
		[JsonPropertyName("official")]
		public string Official { get; set; }

		[JsonPropertyName("common")]
		public string Common { get; set; }
	}

	public class CurrencyInfo
	{
		[JsonPropertyName("name")]
		public string Name { get; set; }

		[JsonPropertyName("symbol")]
		public string Symbol { get; set; }
	}

	public class FlagInfo
	{
		[JsonPropertyName("png")]
		public string Png { get; set; }

		[JsonPropertyName("svg")]
		public string Svg { get; set; }
	}
}
