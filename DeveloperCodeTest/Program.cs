var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
// Register country service to fetch country list from restcountries.com
builder.Services.AddHttpClient<DeveloperCodeTest.Services.ICountryService, DeveloperCodeTest.Services.CountryService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
	.WithStaticAssets();

app.Run();
