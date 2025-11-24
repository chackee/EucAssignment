using EUC.Assignment.Server.Storage.Entities;

namespace EUC.Assignment.Server.Storage;

public interface IContactFormRepository
{
    Task AddAsync(ContactFormEntry entry, CancellationToken ct);
}
