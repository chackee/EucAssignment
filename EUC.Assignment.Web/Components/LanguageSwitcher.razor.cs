using EUC.Assignment.Contracts.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Globalization;

namespace EUC.Assignment.Web.Components;

public partial class LanguageSwitcher : ComponentBase
{
    [Inject]
    private NavigationManager Nav { get; set; }

    [Inject] 
    private IJSRuntime JS { get; set; } = default!;

    private Task SetEnglish() => SetLanguage("en-US");
    private Task SetCzech() => SetLanguage("cs-CZ");

    private async Task SetLanguage(string cultureName)
    {
        var culture = new CultureInfo(cultureName);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        SharedResource.Culture = culture;

        await JS.InvokeVoidAsync("localStorage.setItem", "culture", cultureName);

        Nav.NavigateTo(Nav.Uri, forceLoad: true);
    }
}
