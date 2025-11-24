using EUC.Assignment.Contracts.Dtos;

namespace EUC.Assignment.Server.Services;

public interface IContactFormService
{
    Task<string> CreateFormEntryAsync(ContactFormDto contactFormEntry, CancellationToken ct);
}
