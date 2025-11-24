using EUC.Assignment.Contracts.Dtos;
using EUC.Assignment.Contracts.Enums;
using EUC.Assignment.Web.Resources;
using EUC.Assignment.Web.Services;
using ISO3166;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EUC.Assignment.Web.Pages;

public partial class RegistrationForm : ComponentBase
{
    [Inject]
    private IContactFormApiClient ContactFormApiClient { get; set; }

    [Inject]
    private IBirthNumberParser BirthNumberParser { get; set; }

    [Inject]
    private IJSRuntime JS { get; set; }

    protected ContactFormDto Model { get; set; }
    protected bool IsSubmitting { get; set; }
    protected string ErrorMessage { get; set; }
    protected string SuccessMessage { get; set; }
    protected List<CountryOption> Nationalities { get; set; }

    protected IEnumerable<GenderType> GenderItems { get; } =
        Enum.GetValues<GenderType>();

    protected async override Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();

        Model = new ContactFormDto
        {
            DateOfBirth = null,
            Email = string.Empty,
            FirstName = string.Empty,
            BirthNumber = null,
            HasGdprConsent = false,
            HasNoBirthNumber = false,
            LastName = string.Empty,
        };
    }

    protected string GetGenderText(GenderType gender)
    {
        var key = $"RegistrationForm_Gender_{gender}";
        var text = Resource.ResourceManager.GetString(key, Resource.Culture);

        return string.IsNullOrWhiteSpace(text) ? gender.ToString() : text;
    }

    protected override void OnInitialized()
    {
        Nationalities = Country.List
            .OrderBy(c => c.Name)
            .Select(c => new CountryOption(c.TwoLetterCode, c.Name))
            .ToList();
    }

    protected async Task HandleValidSubmitAsync()
    {
        IsSubmitting = true;
        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            var fileBytes = await ContactFormApiClient.CreateContactFormAsync(Model);
            var fileName = $"contact-form-{DateTime.UtcNow:yyyyMMdd_HHmmss}.json";

            var base64 = Convert.ToBase64String(fileBytes);
            await JS.InvokeVoidAsync("downloadFileFromBytes", fileName, "application/json", base64);

            SuccessMessage = "Form was saved successfully.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "An unexpected error occurred while submitting the form.";
            Console.Error.WriteLine(ex);
        }
        finally
        {
            IsSubmitting = false;
        }
    }

    protected void OnBirthNumberChanged()
    {
        if (!string.IsNullOrWhiteSpace(Model.BirthNumber) && !Model.HasNoBirthNumber)
        {
            var result = BirthNumberParser.Parse(Model.BirthNumber);
            if (result is null)
            {
                return;
            }

            Model.DateOfBirth = result.BirthDate;
            Model.Gender = result.Gender;
        }
    }

    protected IEnumerable<string> NationalityCodes =>
        Nationalities.Select(c => c.Code);

    protected string GetCountryName(string code) =>
        Nationalities.FirstOrDefault(c => c.Code == code)?.Name ?? code;

    public record CountryOption(string Code, string Name);
}
