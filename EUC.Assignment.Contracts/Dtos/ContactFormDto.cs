using EUC.Assignment.Contracts.Enums;
using EUC.Assignment.Contracts.Resources;
using EUC.Assignment.Contracts.Validation;
using System.ComponentModel.DataAnnotations;

namespace EUC.Assignment.Contracts.Dtos;

public class ContactFormDto
{
    [Required(
        ErrorMessageResourceType = typeof(SharedResource),
        ErrorMessageResourceName = nameof(SharedResource.ContactForm_FirstName_Required))]
    public string FirstName { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(SharedResource),
        ErrorMessageResourceName = nameof(SharedResource.ContactForm_LastName_Required))]
    public string LastName { get; set; }

    [BirthNumberRequired(
        nameof(HasNoBirthNumber),
        ErrorMessageResourceType = typeof(SharedResource),
        ErrorMessageResourceName = nameof(SharedResource.ContactForm_BirthNumber_Required))]
    public string BirthNumber { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(SharedResource),
        ErrorMessageResourceName = nameof(SharedResource.ContactForm_DateOfBirth_Required))]
    public DateOnly? DateOfBirth { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(SharedResource),
        ErrorMessageResourceName = nameof(SharedResource.ContactForm_Gender_Required))]
    public GenderType? Gender { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(SharedResource),
        ErrorMessageResourceName = nameof(SharedResource.ContactForm_Email_Required))]
    [EmailAddress]
    public string Email { get; set; }

    [Required(
        ErrorMessageResourceType = typeof(SharedResource),
        ErrorMessageResourceName = nameof(SharedResource.ContactForm_Nationality_Required))]
    public string Nationality { get; set; }

    [Range(typeof(bool), "true", "true",
        ErrorMessageResourceType = typeof(SharedResource),
        ErrorMessageResourceName = nameof(SharedResource.ContactForm_Gdpr_Required))]
    public bool HasGdprConsent { get; set; }

    public bool HasNoBirthNumber { get; set; }
}
