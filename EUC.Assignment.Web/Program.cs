using EUC.Assignment.Contracts.Resources;
using EUC.Assignment.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using System.Globalization;

namespace EUC.Assignment.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        var baseUrl = builder.Configuration.GetValue<string>("BaseApiUrl") ?? throw new InvalidOperationException("BaseApiUrl configuration is missing.");
        builder.Services.AddHttpClient<IContactFormApiClient, ContactFormApiClient>(client =>
        {
            client.BaseAddress = new Uri(baseUrl);
        });

        builder.Services.AddScoped<IBirthNumberParser, BirthNumberParser>();

        builder.Services.AddLocalization(options =>
            options.ResourcesPath = "Resources");

        var app = builder.Build();

        var js = app.Services.GetRequiredService<IJSRuntime>();
        var storedCulture = await js.InvokeAsync<string>("localStorage.getItem", "culture");
        var supportedCultures = new[] { "en-US", "cs-CZ" };

        CultureInfo culture;
        try
        {
            if (!string.IsNullOrWhiteSpace(storedCulture) &&
                supportedCultures.Contains(storedCulture, StringComparer.OrdinalIgnoreCase))
            {
                culture = new CultureInfo(storedCulture);
            }
            else
            {
                culture = new CultureInfo("en-US");
            }
        }
        catch (CultureNotFoundException)
        {
            culture = new CultureInfo("en-US");
        }

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        SharedResource.Culture = culture;

        await app.RunAsync();
    }
}
