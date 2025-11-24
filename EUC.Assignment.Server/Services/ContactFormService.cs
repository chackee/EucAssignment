using AutoMapper;
using EUC.Assignment.Contracts.Dtos;
using EUC.Assignment.Server.Storage;
using EUC.Assignment.Server.Storage.Entities;
using Newtonsoft.Json;

namespace EUC.Assignment.Server.Services;

public class ContactFormService(
    IContactFormRepository contactFormRepository,
    ILogger<ContactFormService> logger,
    IMapper mapper) 
    : IContactFormService
{
    public async Task<string> CreateFormEntryAsync(ContactFormDto contactFormEntry, CancellationToken ct)
    {
        try
        {
            var entity = mapper.Map<ContactFormEntry>(contactFormEntry);
            await contactFormRepository.AddAsync(entity, ct);

            var json = JsonConvert.SerializeObject(contactFormEntry);
            return json;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating contact form entry");
            throw;
        }
    }
}
