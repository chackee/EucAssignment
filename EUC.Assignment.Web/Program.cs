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

        builder.Services.AddHttpClient<IContactFormApiClient, ContactFormApiClient>(client =>
        {
            client.BaseAddress = new Uri("http://localhost:5078/");
        });

        builder.Services.AddScoped<IBirthNumberParser, BirthNumberParser>();

        builder.Services.AddLocalization(options =>
            options.ResourcesPath = "Resources");

        var app = builder.Build();

        var js = app.Services.GetRequiredService<IJSRuntime>();
        var storedCulture = await js.InvokeAsync<string>("localStorage.getItem", "culture");

        CultureInfo culture;
        if (!string.IsNullOrWhiteSpace(storedCulture))
        {
            culture = new CultureInfo(storedCulture);
        }
        else
        {
            culture = new CultureInfo("en-US");
        }

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        EUC.Assignment.Web.Resources.Resource.Culture = culture;

        await app.RunAsync();
    }
}
