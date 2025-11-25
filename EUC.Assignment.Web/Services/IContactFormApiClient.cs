using EUC.Assignment.Contracts.Dtos;

namespace EUC.Assignment.Web.Services;

public interface IContactFormApiClient
{
    Task<byte[]> CreateContactFormAsync(ContactFormDto dto, CancellationToken cancellationToken = default);
}
