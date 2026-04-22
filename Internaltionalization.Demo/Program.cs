//using Microsoft.AspNetCore.Components.Web;  
using Internaltionalization.Demo.Services;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<ExpenseService>();
builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});
builder.Services.AddRazorPages()
    .AddViewLocalization();

var supportedCultures = new[]
{
    new CultureInfo("en-IN"),
    new CultureInfo("hi-IN")
};

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new("en-IN"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};



var app = builder.Build();
app.UseRequestLocalization(localizationOptions);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();





//PageTitle
//GreetingMessage
//DateLabel
//OkButton



//Browser Request
//   ↓
//RequestLocalization Middleware
//   ↓
//Detect Culture
//   ↓
//Set Thread Culture
//   ↓
//Load .resx
//   ↓
//Render Razor Page

