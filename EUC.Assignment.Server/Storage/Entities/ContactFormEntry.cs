using EUC.Assignment.Contracts.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EUC.Assignment.Server.Storage.Entities;

[Table("ContactFormEntries")]
public class ContactFormEntry
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; }

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; }
    
    [MaxLength(20)]
    public string BirthNumber { get; set; }

    [Required]
    [Column(TypeName = "date")]
    public DateOnly DateOfBirth { get; set; }

    [Required]
    public GenderType Gender { get; set; }

    [Required]
    [MaxLength(256)]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [MaxLength(2)]
    public string Nationality { get; set; }

    [Required]
    public bool HasGdprConsent { get; set; }
}
