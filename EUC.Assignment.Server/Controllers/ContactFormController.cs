using EUC.Assignment.Contracts.Dtos;
using EUC.Assignment.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace EUC.Assignment.Server.Controllers;

[ApiController]
[Route("[controller]")]
public class ContactFormController(
    IContactFormService service)
    : ControllerBase
{
    [HttpPost("contactFormEntry")]
    public async Task<ActionResult> CreateAsync([FromBody] ContactFormDto contactFormEntry, CancellationToken ct)
    {
        var serializedJson = await service.CreateFormEntryAsync(contactFormEntry, ct);
        if (string.IsNullOrWhiteSpace(serializedJson))
        {
            return NoContent();
        }

        var bytes = System.Text.Encoding.UTF8.GetBytes(serializedJson);
        var fileName = $"contact-form-{DateTime.UtcNow:yyyyMMdd_HHmmss}.json";

        return File(
            bytes,
            "application/json",
            fileName
        );
    }
}
