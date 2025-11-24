using EUC.Assignment.Contracts.Enums;
using System.ComponentModel.DataAnnotations;

namespace EUC.Assignment.Contracts.Dtos;

public class ContactFormDto
{
    [Required]
    public string FirstName { get; set; }

    [Required]
    public string LastName { get; set; }

    // Rodné číslo – Required, ale jen když není zaškrtnuto „Nemám RČ“
    public string? BirthNumber { get; set; }

    [Required]
    public DateOnly? DateOfBirth { get; set; }

    [Required]
    public GenderType Gender { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Nationality { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Musíte souhlasit se zpracováním osobních údajů.")]
    public bool HasGdprConsent { get; set; }

    public bool HasNoBirthNumber { get; set; }
}
