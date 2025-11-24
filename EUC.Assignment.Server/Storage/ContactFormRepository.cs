using EUC.Assignment.Server.Storage.Entities;

namespace EUC.Assignment.Server.Storage;

public class ContactFormRepository(
    EucDbContext context) 
    : IContactFormRepository
{
    public async Task AddAsync(ContactFormEntry entry, CancellationToken ct)
    {
        context.ContactFormEntries.Add(entry);
        await context.SaveChangesAsync(ct);
    }
}
