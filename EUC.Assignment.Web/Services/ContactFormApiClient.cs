using EUC.Assignment.Contracts.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace EUC.Assignment.Web.Services;

public class ContactFormApiClient(
    HttpClient httpClient) : IContactFormApiClient
{
    public async Task<byte[]> CreateContactFormAsync(ContactFormDto dto, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync("ContactForm/contactFormEntry", dto, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return Array.Empty<byte>();
        }

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }

        var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new HttpRequestException(
            $"Error while submitting contact form. Status code: {(int)response.StatusCode}, content: {errorContent}");
    }
}
