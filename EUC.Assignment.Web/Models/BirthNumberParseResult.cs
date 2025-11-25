using EUC.Assignment.Contracts.Enums;

namespace EUC.Assignment.Web.Models;

public sealed record BirthNumberParseResult(DateOnly BirthDate, GenderType Gender)
{
}
