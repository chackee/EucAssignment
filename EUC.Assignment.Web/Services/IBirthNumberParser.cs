using EUC.Assignment.Web.Models;

namespace EUC.Assignment.Web.Services;

public interface IBirthNumberParser
{
    BirthNumberParseResult Parse(string birthNumber);
}
